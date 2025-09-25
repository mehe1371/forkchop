using Authentication.Application.Abstractions;

namespace Authentication.Application.Auth;

public class ChangePasswordRequestHandler(IAuthenticationContext db, ITokenDb tokenDb) : BaseHandler<ChangePasswordRequest>
{
    public override async Task<Result> Handle(ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        var user = await db.Users
            .Include(u => u.Sessions)
            .SingleOrDefaultAsync(u => u.Id == request.UserId);

        if (user is null)
            return Fail(Failure.InvalidInput, "کاربر موردنظر وجود ندارد");

        var authResult = user.VerifyPassword(request.CurrentPassword);
        if (!authResult.Successful)
            return Fail(Failure.InvalidInput, "رمز عبور فعلی صحیح نیست");

        var result = user.ChangePassword(request.NewPassword);
        if (!result.Successful)
            return Fail(result);

        foreach (var session in user.Sessions.Where(x => x.RefreshToken != request.RefreshToken))
            await tokenDb.Remove(session.RefreshToken);

        user.PurgeSessionsExcept(request.RefreshToken);

        await db.SaveChangesAsync();

        return Pass();
    }
}