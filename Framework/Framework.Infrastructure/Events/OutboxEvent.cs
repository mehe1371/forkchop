using Framework.Infrastructure.Utilities;
using Newtonsoft.Json;

namespace Framework.Infrastructure.Events;

public class OutboxEvent
{
    public Guid Id { get; set; }
    public long Timestamp { get; set; }
    public Type Type { get; set; } = default!;
    public string Payload { get; set; } = string.Empty;

    private OutboxEvent() { }

    public OutboxEvent(object @event)
    {
        Id = Guid.NewGuid();
        Timestamp = DateUtilities.GetTimestamp();
        Type = @event.GetType();
        Payload = JsonConvert.SerializeObject(@event);
    }
}