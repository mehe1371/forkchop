using Authentication.Application.Abstractions;

namespace Authentication.Application.Auth;

public class ActivateUserRequestHandler(IAuthenticationContext db)
    : BaseHandler<ActivateUserRequest>
{
    public override async Task<Result> Handle(ActivateUserRequest request, CancellationToken cancellationToken)
    {
        var user = await db.Users
            .Include(u => u.Sessions)
            .SingleOrDefaultAsync(u => u.Id == request.UserId);

        if (user is null)
            return Fail(Failure.NotFound, "کاربر موردنظر وجود ندارد");

        var result = user.Activate();
        if (!result.Successful)
            return Fail(result);

        await db.SaveChangesAsync(cancellationToken);

        return Pass();
    }
}