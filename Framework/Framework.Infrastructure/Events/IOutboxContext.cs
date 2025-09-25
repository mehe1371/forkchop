
using Microsoft.EntityFrameworkCore;

namespace Framework.Infrastructure.Events;

public interface IOutboxContext
{
    DbSet<OutboxEvent> Outbox { get; }
}