using Authentication.Application.Abstractions;
using Authentication.Infrastructure.Database;
using Framework.Infrastructure.Events;
using Framework.Infrastructure.Logging;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using Serilog;

namespace Authentication.Infrastructure;

public static class DependencyInjection
{
    public static void AddInfrastructureServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddDbContext<IAuthenticationContext, AuthenticationContext>(options =>
        {
            string connectionString = builder.Configuration.GetConnectionString("MSSQL")!;
            options
                .UseSqlServer(connectionString)
                .UseSeeding();
        });
        builder.Services.AddStackExchangeRedisCache(redis =>
        {
            redis.Configuration = builder.Configuration.GetConnectionString("Redis");
        });
        builder.Services.AddSingleton<ITokenDb, TokenDb>();
        builder.Host.UseSerilog((context, config) =>
        {
            config
                .MinimumLevel.Error()
                .WriteTo.OutboxSink<AuthenticationContext>(builder.Services.BuildServiceProvider());
        });

        builder.Services.AddQuartz(options =>
        {
            var jobKey = JobKey.Create(nameof(OutboxPublisherJob<AuthenticationContext>));
            options
                .AddJob<OutboxPublisherJob<AuthenticationContext>>(jobKey)
                .AddTrigger(trigger =>
                {
                    trigger
                        .ForJob(jobKey)
                        .WithSimpleSchedule(schedule => schedule.WithIntervalInSeconds(5).RepeatForever());
                });
        });
        builder.Services.AddQuartzHostedService();
        builder.Services.AddScoped<IMultibusOutbox, MultibusOutbox<AuthenticationContext>>();
    }
}