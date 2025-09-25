using Microsoft.EntityFrameworkCore;

namespace Framework.Infrastructure.Events;

public class OutboxQueue<TContext>(TContext dbContext) : IOutboxQueue
    where TContext : DbContext, IOutboxContext
{
    public async Task Enqueue(object @event)
    {
        await dbContext.Outbox
            .AddAsync(new OutboxEvent(@event));
    }

    public async Task ExecuteEnqueue(object @event)
    {
        await dbContext.Outbox
            .AddAsync(new OutboxEvent(@event));

        await dbContext.SaveChangesAsync();
    }
}