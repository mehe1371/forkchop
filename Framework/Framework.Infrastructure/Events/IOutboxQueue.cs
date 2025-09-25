namespace Framework.Infrastructure.Events;

public interface IOutboxQueue
{
    Task Enqueue(object @event);
    Task ExecuteEnqueue(object @event);
}