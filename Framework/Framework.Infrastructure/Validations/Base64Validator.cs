using FluentValidation;

namespace Framework.Infrastructure.Validations;

public static class Base64Validator
{
    public static IRuleBuilderOptions<T, string?> ValidBase64String<T>(this IRuleBuilder<T, string?> ruleBuilder)
    {
        return ruleBuilder.Must(base64Str =>
        {
            if (string.IsNullOrEmpty(base64Str))
                return true;

            var buffer = new Span<byte>(new byte[base64Str.Length]);
            return Convert.TryFromBase64String(base64Str, buffer, out _);
        });
    }
}