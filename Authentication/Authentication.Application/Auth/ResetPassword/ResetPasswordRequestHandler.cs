using Authentication.Application.Abstractions;

namespace Authentication.Application.Auth;

public class ResetPasswordRequestHandler(IAuthenticationContext db)
    : BaseHandler<ResetPasswordRequest>
{
    public override async Task<Result> Handle(ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        var user = await db.Users
            .SingleOrDefaultAsync(m => m.RecoveryToken == request.RecoveryToken);

        if (user is null)
            return Fail(Failure.InvalidInput, "توکن ارسال شده معتبر نیست");

        var result = user.ResetPassword(request.Password);
        if (!result.Successful)
            return Fail(result);

        await db.SaveChangesAsync();

        return Pass();
    }
}