using Authentication.Application.Consumers;
using FluentValidation;
using Framework.Authentication;
using Framework.Infrastructure.Events;
using Framework.Infrastructure.Validations;
using MassTransit;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Authentication.Application;

public static class DependencyInjection
{
    public static void AddApplicationServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            config.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        });
        builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        builder.Services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());
        builder.Services.AddJwtAuthentication();
        builder.Services.AddJwtProvider();
        builder.ConfigureBrokers();
    }

    private static void ConfigureBrokers(this WebApplicationBuilder builder)
    {
        builder.Services.AddMassTransit<IInternalBus>(busConfiguration =>
        {
            busConfiguration.SetKebabCaseEndpointNameFormatter();

            var instanceId = Guid.NewGuid().ToString();
            busConfiguration.AddConsumer<SuspendUserConsumer>().Endpoint(e => e.InstanceId = instanceId);
            busConfiguration.AddConsumer<CreateUserConsumer>().Endpoint(e => e.InstanceId = instanceId);
            busConfiguration.AddConsumer<UpdateUserConsumer>().Endpoint(e => e.InstanceId = instanceId);

            busConfiguration.UsingRabbitMq((context, config) =>
            {
                config.Host(new Uri(builder.Configuration["RabbitMQ:Host"]!), host =>
                {
                    host.Username(builder.Configuration["RabbitMQ:UserName"]!);
                    host.Password(builder.Configuration["RabbitMQ:Password"]!);
                });
                config.ConfigureEndpoints(context);
            });
        });
        builder.Services.AddMassTransit<IExternalBus>(busConfiguration =>
        {
            busConfiguration.SetKebabCaseEndpointNameFormatter();
            busConfiguration.UsingRabbitMq((context, config) =>
            {
                config.Host(new Uri(builder.Configuration["RabbitMQ:Host"]!), host =>
                {
                    host.Username(builder.Configuration["RabbitMQ:UserName"]!);
                    host.Password(builder.Configuration["RabbitMQ:Password"]!);
                });
                config.ConfigureEndpoints(context);
            });
        });
    }
}