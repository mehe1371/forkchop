using Framework.Infrastructure.Outputs;

namespace Framework.Infrastructure.Domain;

public abstract class BaseEntity<TKey>
    where TKey : struct
{
    public TKey Id { get; set; }
    public DateTime Timestamp { get; set; }
    public DateTime CreationTimestamp { get; set; }

    protected BaseEntity()
    {
        Timestamp = CreationTimestamp = DateTime.Now;
    }
    protected void RefreshTimestamp()
    {
        Timestamp = DateTime.Now;
    }

    protected static Result Pass() => new();
    protected static Result<TData> Pass<TData>(TData data) =>
        new() { Data = data };
    protected static Result Fail(Failure failure, string message) =>
        new() { Failure = failure, Message = message };
    protected static Result Fail(Result result) =>
        new() { Message = result.Message, Failure = result.Failure };
    protected static Result Fail<TSource>(Result<TSource> result) =>
        new() { Message = result.Message, Failure = result.Failure };
}