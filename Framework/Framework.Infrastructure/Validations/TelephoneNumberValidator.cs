using FluentValidation;
using System.Text.RegularExpressions;

namespace Framework.Infrastructure.Validations;

public static class TelephoneNumberValidator
{
    public static IRuleBuilderOptions<T, string> ValidTelephoneNumber<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .Must(telephone => telephone is null || (telephone.Length >= 4 && telephone.Length <= 12 && Regex.IsMatch(telephone, "^(?:0\\d{1,3}-\\d{4,}|[0-9]+)$")));
    }
}