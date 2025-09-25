
using FluentValidation;

namespace Authentication.Application.Auth;

public class ChangePasswordValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("وارد کردن شناسه کاربر الزامی است");

        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .WithMessage("وارد کردن رمز عبور کاربر الزامی است");
    }
}