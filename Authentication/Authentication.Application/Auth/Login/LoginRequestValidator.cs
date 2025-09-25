
using FluentValidation;

namespace Authentication.Application.Auth;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty()
            .WithMessage("نام کاربری وارد نشده است");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("رمز عبور وارد نشده است");
    }
}