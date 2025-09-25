using Authentication.Application.Auth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.Api.Controllers;

public class AuthEndpoint : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder builder)
    {
        builder.MapPost("api/login", Login);
        builder.MapPost("api/logout", Logout);
        builder.MapPost("api/register", Register);
        builder.MapGet("api/refresh", Refresh);
        builder.MapPost("api/reset_password", ResetPassword);

        builder.MapPost("api/change_password", ChangePassword)
            .AddEndpointFilter<RequestOwnerBinder>()
            .RequireAuthorization(new AuthorizeAttribute());
    }

    public async Task<IResult> Login(
        [FromBody] LoginRequest request,
        [FromServices] IMediator mediator,
        HttpContext httpContext)
    {
        var result = await mediator.Send(request);
        if (!result.Successful)
            return result.MapIResult();

        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddYears(1)
        };
        httpContext.Response.Cookies.Append("CHOCOLATE-CHIP", result.Data.RefreshToken, cookieOptions);

        return Results.Ok(new
        {
            result.Data.DisplayName,
            result.Data.AccessToken
        });
    }

    public async Task<IResult> Register(
        CreateUserRequest request,
        [FromServices] IMediator mediator,
        HttpContext httpContext)
    {
        var result = await mediator.Send(request);
        if (!result.Successful)
            return result.MapIResult();

        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddYears(1)
        };
        httpContext.Response.Cookies.Append("CHOCOLATE-CHIP", result.Data.RefreshToken, cookieOptions);

        return Results.Ok(result.Data.AccessToken);
    }

    public async Task<IResult> Logout([FromServices] IMediator mediator, HttpContext httpContext)
    {
        var refreshTokenCookie = httpContext.Request.Cookies["CHOCOLATE-CHIP"];
        if (string.IsNullOrEmpty(refreshTokenCookie))
            return Results.Unauthorized();

        if (!Guid.TryParse(refreshTokenCookie, out Guid refreshToken))
            return Results.Unauthorized();

        var result = await mediator.Send(new LogoutRequest { RefreshToken = refreshToken });

        return result.MapIResult();
    }

    public async Task<IResult> Refresh(
        [FromServices] IMediator mediator,
        HttpContext httpContext)
    {
        var refreshTokenCookie = httpContext.Request.Cookies["CHOCOLATE-CHIP"];
        if (string.IsNullOrEmpty(refreshTokenCookie))
            return Results.Unauthorized();

        if (!Guid.TryParse(refreshTokenCookie, out Guid refreshToken))
            return Results.Unauthorized();

        var result = await mediator.Send(new RefreshRequest { RefreshToken = refreshToken });

        return result.MapIResult();
    }

    public async Task<IResult> ResetPassword(
        [FromBody] ResetPasswordRequest request,
        [FromServices] IMediator mediator)
    {
        var result = await mediator.Send(request);
        return result.MapIResult();
    }

    public async Task<IResult> ChangePassword(
        [FromBody] ChangePasswordRequest request,
        [FromServices] IMediator mediator,
        HttpContext httpContext)
    {
        var refreshTokenCookie = httpContext.Request.Cookies["CHOCOLATE-CHIP"];
        if (string.IsNullOrEmpty(refreshTokenCookie))
            return Results.Unauthorized();

        if (!Guid.TryParse(refreshTokenCookie, out Guid refreshToken))
            return Results.Unauthorized();

        request.RefreshToken = refreshToken;

        var result = await mediator.Send(request);
        return result.MapIResult();
    }
}