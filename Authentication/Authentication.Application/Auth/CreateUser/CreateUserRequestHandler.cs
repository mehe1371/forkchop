using Authentication.Application.Abstractions;
using Framework.Authentication.Services;

namespace Authentication.Application.Auth;

public class CreateUserRequestHandler(IAuthenticationContext db, ITokenDb tokenDb, JwtProvider jwtProvider)
    : BaseHandler<CreateUserRequest, CreateUserDto>
{
    public override async Task<Result<CreateUserDto>> Handle(CreateUserRequest request, CancellationToken cancellationToken)
    {
        var duplicateUser = await db.Users
            .SingleOrDefaultAsync(m => m.UserName == request.UserName);

        if (duplicateUser != null)
            return Fail(Failure.InvalidInput, "نام کاربری تکراری می باشد، در صورتی که رمز عبور را فراموش کردید می توانید آن را بازیابی کنید");

        Result<User> result = User.Create(
            request.UserName,
            request.Password,
            request.Role,
            request.DisplayName,
            request.Id
        );

        if (!result.Successful)
            return Fail(result);

        var user = result.Data;

        var sessionResult = user.CreateSession();
        if (!sessionResult.Successful)
            return Fail(sessionResult);

        var refreshToken = sessionResult.Data.RefreshToken;
        await tokenDb.Store(refreshToken, new(user.Id, user.UserName, user.Roles, user.GroupId));

        await db.Users.AddAsync(user);

        await db.SaveChangesAsync();

        string accessToken = jwtProvider.Generate(
            user.Id,
            user.UserName,
            user.Roles,
            DateTime.UtcNow.AddMinutes(15)
        );

        return Pass(new CreateUserDto
        {
            RefreshToken = refreshToken.ToString(),
            AccessToken = accessToken
        });
    }
}