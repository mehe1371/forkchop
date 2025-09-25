
using FluentValidation;

namespace Framework.Infrastructure.Validations;

public static class PhoneNumberValidator
{
    public static IRuleBuilderOptions<T, string> ValidPhoneNumber<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .Must(phone => phone is null || (phone.Length == 11 && phone.StartsWith("09")));
    }
}