using Authentication.Application.Abstractions;

namespace Authentication.Application.Auth;

public class UpdateUserRequestHandler(IAuthenticationContext db) : BaseHandler<UpdateUserRequest>
{
    public override async Task<Result> Handle(UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var user = await db.Users
            .SingleOrDefaultAsync(u => u.Id == request.Id);

        if (user is null)
            return Fail(Failure.NotFound, "کاربر موردنظر وجود ندارد");

        var result = user.Update(request.DisplayName, request.Roles);
        if (!result.Successful)
            return Fail(result);

        await db.SaveChangesAsync(cancellationToken);

        return Pass();
    }
}