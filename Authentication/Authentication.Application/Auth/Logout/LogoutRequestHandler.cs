using Authentication.Application.Abstractions;

namespace Authentication.Application.Auth;

public class LogoutRequestHandler(IAuthenticationContext db, ITokenDb tokenDb)
    : BaseHandler<LogoutRequest>
{
    public override async Task<Result> Handle(LogoutRequest request, CancellationToken cancellationToken)
    {
        await db.Sessions
            .Where(s => s.RefreshToken == request.RefreshToken)
            .ExecuteDeleteAsync();

        await tokenDb.Remove(request.RefreshToken);

        return Pass();
    }
}