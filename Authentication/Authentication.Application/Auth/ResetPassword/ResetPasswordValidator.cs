
using FluentValidation;

namespace Authentication.Application.Auth;

public class ResetPasswordValidator : AbstractValidator<ResetPasswordRequest>
{
    public ResetPasswordValidator()
    {
        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("رمز عبور وارد نشده است");

        RuleFor(x => x.RecoveryToken)
            .NotEmpty()
            .WithMessage("توکن تغییر رمز عبور وارد نشده است");
    }
}