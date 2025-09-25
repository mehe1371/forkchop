using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Quartz;

namespace Framework.Infrastructure.Events;

[DisallowConcurrentExecution]
public class OutboxPublisherJob<TContext>(
    TContext dbContext,
    IPublishEndpoint publishEndpoint,
    ILogger<OutboxPublisherJob<TContext>> logger
    ) : IJob
    where TContext : DbContext
{
    public async Task Execute(IJobExecutionContext context)
    {
        var @events = await dbContext.Set<OutboxEvent>()
            .OrderByDescending(e => e.Timestamp)
            .Take(10)
            .ToListAsync();

        if (!@events.Any())
            return;

        foreach (var @event in @events)
        {
            object payload = JsonConvert.DeserializeObject(@event.Payload, @event.Type)!;
            try
            {
                await publishEndpoint.Publish(payload);

                dbContext.Set<OutboxEvent>().Remove(@event);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, exception.Message);
            }
        }
        await dbContext.SaveChangesAsync(context.CancellationToken);
    }
}