using Framework.Infrastructure.Outputs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Framework.Infrastructure.Api;

public static class ApiResult
{
    public static IActionResult MapIActionResult(this Result result) =>
        new ObjectResult(result.Message)
        {
            StatusCode = ToStatusCode(result.Failure),
        };

    public static IActionResult MapIActionResult<TData>(this Result<TData> result) =>
        new ObjectResult(result.Successful ? result.Data : result.Message)
        {
            StatusCode = ToStatusCode(result.Failure),
        };

    public static IResult MapIResult(this Result result) =>
        Results.Json(
            data: result.Message,
            statusCode: ToStatusCode(result.Failure)
        );

    public static IResult MapIResult<TData>(this Result<TData> result) =>
        Results.Json(
            data: result.Successful ? result.Data : result.Message,
            statusCode: ToStatusCode(result.Failure)
        );

    private static int ToStatusCode(Failure failure) => failure switch
    {
        Failure.InvalidInput => 400,
        Failure.WrongCredentials => 401,
        Failure.AccessDenied => 403,
        Failure.NotFound => 404,
        Failure.Internal => 500,
        _ => 200
    };
}