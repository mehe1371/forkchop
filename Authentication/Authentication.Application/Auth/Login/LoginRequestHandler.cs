using Authentication.Application.Abstractions;
using Framework.Authentication.Services;

namespace Authentication.Application.Auth;

public class LoginRequestHandler(IAuthenticationContext db, JwtProvider jwtProvider, ITokenDb tokenDb)
    : BaseHandler<LoginRequest, LoginDto>
{
    public override async Task<Result<LoginDto>> Handle(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await db.Users
            .Include(u => u.Sessions)
            .SingleOrDefaultAsync(u => u.UserName == request.UserName);

        if (user is null)
            return Fail(Failure.WrongCredentials, "نام کاربری و یا رمز عبور اشتباه است");

        var authResult = user.VerifyPassword(request.Password);
        if (!authResult.Successful)
            return Fail(authResult);

        if (user.Suspended)
            return Fail(Failure.WrongCredentials, "حساب کاربری شما مسدود شده است");

        var sessionResult = user.CreateSession();
        if (!sessionResult.Successful)
            return Fail(sessionResult);

        var refreshToken = sessionResult.Data.RefreshToken;
        await tokenDb.Store(refreshToken, new(user.Id, user.UserName, user.Roles, user.GroupId));

        await db.SaveChangesAsync(cancellationToken);

        string accessToken = jwtProvider.Generate(
            user.Id,
            user.UserName,
            user.Roles,
            DateTime.UtcNow.AddMinutes(15),
            user.GroupId
        );

        return Pass(new LoginDto
        {
            DisplayName = user.DisplayName,
            RefreshToken = refreshToken.ToString(),
            AccessToken = accessToken,
        });
    }
}