using MediatR;

namespace Framework.Infrastructure.Outputs;

public abstract class BaseHandler<TRequest, TData> : IRequestHandler<TRequest, Result<TData>>
    where TRequest : IRequest<Result<TData>>
{
    public abstract Task<Result<TData>> Handle(TRequest request, CancellationToken cancellationToken);
    public Result<TData> Fail(Failure failure, string message) => new() { Failure = failure, Message = message };
    public Result<TData> Fail(Result result) => new() { Failure = result.Failure, Message = result.Message };
    public Result<TData> Fail<TSource>(Result<TSource> result) => new() { Failure = result.Failure, Message = result.Message };
    public Result<TData> Pass(TData data) => new Result<TData>() { Data = data };
}

public abstract class BaseHandler<TRequest> : IRequestHandler<TRequest, Result>
    where TRequest : IRequest<Result>
{
    public abstract Task<Result> Handle(TRequest request, CancellationToken cancellationToken);
    public Result Fail(Failure failure, string message) => new() { Failure = failure, Message = message };
    public Result Fail(Result result) => new() { Failure = result.Failure, Message = result.Message };
    public Result Fail<TSource>(Result<TSource> result) => new() { Failure = result.Failure, Message = result.Message };
    public Result Pass() => new();
}