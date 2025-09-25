using Authentication.Application.Abstractions;

namespace Authentication.Application.Auth;

public class PurgeSessionsRequestHandler(IAuthenticationContext db, ITokenDb tokenDb)
    : BaseHandler<PurgeSessionsRequest>
{
    public override async Task<Result> Handle(PurgeSessionsRequest request, CancellationToken cancellationToken)
    {
        var user = await db.Users
            .Include(u => u.Sessions)
            .SingleOrDefaultAsync(u => u.Id == request.UserId);

        if (user is null)
            return Fail(Failure.NotFound, "کاربر موردنظر وجود ندارد");

        foreach (var session in user.Sessions)
            await tokenDb.Remove(session.RefreshToken);

        await db.SaveChangesAsync(cancellationToken);

        return Pass();
    }
}