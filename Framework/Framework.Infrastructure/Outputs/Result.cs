
namespace Framework.Infrastructure.Outputs;

public class Result
{
    public Failure Failure { get; init; }
    public string? Message { get; init; }
    public bool Successful => Failure == default;
    public static Result Pass() => new();
    public static Result Fail(Failure failure, string message) => new() { Failure = failure, Message = message };
    public void ThrowIfFailed()
    {
        if (Failure != default)
            throw new InvalidOperationException(Message);
    }
}

public class Result<TData>
{
    public Failure Failure { get; init; }
    public string? Message { get; init; }
    public bool Successful => Failure == default;
    public TData Data { get; init; } = default!;
    public static Result<TData> Pass(TData data) => new() { Data = data };
    public static Result<TData> Fail(Failure failure, string? message) => new() { Failure = failure, Message = message };
    public void ThrowIfFailed()
    {
        if (Failure != default)
            throw new InvalidOperationException(Message);
    }

    public static implicit operator Result<TData>(Result result) =>
        new Result<TData>() { Failure = result.Failure, Message = result.Message };
}