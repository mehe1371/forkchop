using FluentValidation;
using Framework.Infrastructure.Outputs;
using MediatR;

namespace Framework.Infrastructure.Validations;

public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    where TResponse : Result
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);

            var validationResults = await Task.WhenAll(
                validators.Select(v => v.ValidateAsync(context, cancellationToken))
            );

            var firstError = validationResults
                .Where(r => r.Errors.Any())
                .SelectMany(r => r.Errors)
                .FirstOrDefault()?.ErrorMessage;

            if (!string.IsNullOrEmpty(firstError))
            {
                Result result = new Result
                {
                    Failure = Failure.InvalidInput,
                    Message = firstError
                };
                return (TResponse)result;
            }
        }
        return await next();
    }
}