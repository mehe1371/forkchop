using FluentValidation;
using System.Net.Mail;

namespace Framework.Infrastructure.Validations;

public static class EmailValidator
{
    public static IRuleBuilderOptions<T, string> ValidEmail<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder.Must(email =>
        {
            if (string.IsNullOrEmpty(email))
                return true;

            var address = new MailAddress(email);
            return string.IsNullOrEmpty(address.DisplayName);
        });
    }
}