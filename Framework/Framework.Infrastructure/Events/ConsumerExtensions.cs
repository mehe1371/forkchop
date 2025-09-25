using MassTransit;
using System.Reflection;

namespace Framework.Infrastructure.Events;

public static class ConsumerExtensions
{
    public static void AddConsumers(this IRegistrationConfigurator configurator, Assembly assembly, string instanceId)
    {
        var consumers = assembly.GetTypes()
            .Where(t =>
                !t.IsAbstract &&
                t.IsClass &&
                t.GetInterfaces().Any(i =>
                    i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IConsumer<>)
                )
            ).ToList();

        foreach (var consumer in consumers)
        {
            configurator
                .AddConsumer(consumer)
                .Endpoint(e => e.InstanceId = instanceId);
        }
    }
}