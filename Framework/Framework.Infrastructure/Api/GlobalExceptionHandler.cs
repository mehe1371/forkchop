using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace Framework.Infrastructure.Api;

public class GlobalExceptionHandler : IExceptionHandler
{
    public async virtual ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        await httpContext.Response.WriteAsync("خطا در ارسال اطلاعات به سرور. لطفا بعدا مجددا تلاش نمایید.", cancellationToken);
        return true;
    }
}