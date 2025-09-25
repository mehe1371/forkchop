using Authentication.Application.Abstractions;

namespace Authentication.Application.Auth;

public class SuspendUserRequestHandler(IAuthenticationContext db, ITokenDb tokenDb) : BaseHandler<SuspendUserRequest>
{
    public override async Task<Result> Handle(SuspendUserRequest request, CancellationToken cancellationToken)
    {
        var user = await db.Users
            .Include(u => u.Sessions)
            .SingleOrDefaultAsync(u => u.Id == request.UserId);

        if (user is null)
            return Fail(Failure.NotFound, "کاربر موردنظر وجود ندارد");

        foreach (var session in user.Sessions)
            await tokenDb.Remove(session.RefreshToken);

        var result = user.Suspend();
        if (!result.Successful)
            return Fail(result);

        await db.SaveChangesAsync(cancellationToken);

        return Pass();
    }
}