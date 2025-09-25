using FluentValidation;
using System.Text.RegularExpressions;

namespace Framework.Infrastructure.Validations;

public static class WebsiteValidator
{
    public static IRuleBuilderOptions<T, string?> ValidWebsite<T>(this IRuleBuilder<T, string?> ruleBuilder)
    {
        return ruleBuilder
            .Must(url => url is null || Regex.IsMatch(url, @"^$|^https?:\/\/([a-zA-Z0-9-]+\.)?[a-zA-Z0-9-]+\.[a-zA-Z]{2,}(\/)?$"));
    }
}