using FluentValidation;
using System.Text.RegularExpressions;

namespace Framework.Infrastructure.Validations;

public static class RegistrationNumberValidator
{
    public static IRuleBuilderOptions<T, string?> ValidRegistrationNumber<T>(this IRuleBuilder<T, string?> ruleBuilder)
    {
        return ruleBuilder
            .Must(number => number is null || (number.Length == 6 && Regex.IsMatch(number, "^\\d+$")));
    }
}