using FluentValidation;

namespace Framework.Infrastructure.Validations;

public static class UserNameValidator
{
    public static IRuleBuilderOptions<T, string> ValidUserName<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder.Must(userName =>
        {
            if (string.IsNullOrEmpty(userName))
                return true;

            char[] allowedCharacters = ['a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q',
                'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z', '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', '_', '.'];

            if (userName.Any(c => !allowedCharacters.Contains(c)))
                return false;

            return true;
        });
    }
}