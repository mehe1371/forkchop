using Authentication.Application.Abstractions;
using Framework.Authentication.Services;

namespace Authentication.Application.Auth;

public class RefreshRequestHandler(ITokenDb tokenDb, JwtProvider jwtProvider)
    : BaseHandler<RefreshRequest, string>
{
    public override async Task<Result<string>> Handle(RefreshRequest request, CancellationToken cancellationToken)
    {
        var user = await tokenDb.Get(request.RefreshToken);
        if (user is null)
            return Fail(Failure.WrongCredentials, "توکن وارد شده معتبر نیست");

        string accessToken = jwtProvider.Generate(
            user.Id,
            user.UserName,
            user.Roles,
            DateTime.UtcNow.AddMinutes(15),
            user.GroupId
        );

        return Pass(accessToken);
    }
}