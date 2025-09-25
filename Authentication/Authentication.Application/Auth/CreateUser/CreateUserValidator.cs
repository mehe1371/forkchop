using FluentValidation;

namespace Authentication.Application.Auth;

public class CreateUserValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty()
            .WithMessage("نام کاربری وارد نشده است");

        RuleFor(x => x.UserName)
            .MaximumLength(30)
            .WithMessage("نام کاربری می‌تواند حداکثر 30 کاراکتر داشته باشد");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("رمز عبور وارد نشده است");

        RuleFor(x => x.Password)
            .MaximumLength(30)
            .WithMessage("رمز عبور می‌تواند حداکثر 30 کاراکتر داشته باشد");

        RuleFor(x => x.Role)
            .NotEmpty()
            .WithMessage("نقش کاربری وارد نشده است");
    }
}