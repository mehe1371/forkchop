using FluentValidation;

namespace Framework.Infrastructure.Validations;

public static class ShortDateValidator
{
    public static IRuleBuilderOptions<T, int?> ValidShortDate<T>(this IRuleBuilder<T, int?> ruleBuilder)
    {
        return ruleBuilder
            .Must(date =>
            {
                if (!date.HasValue)
                    return true;

                int month = date.Value % 100;
                if (month < 1 || month > 12)
                    return false;

                int year_LeftmostTwo = date.Value / 10000;
                if (year_LeftmostTwo is not 13 and not 14)
                    return false;

                return true;
            });
    }

    public static IRuleBuilderOptions<T, int> ValidShortDate<T>(this IRuleBuilder<T, int> ruleBuilder)
    {
        return ruleBuilder
            .Must(date =>
            {
                int month = date % 100;
                if (month < 1 || month > 12)
                    return false;

                int year_LeftmostTwo = date / 10000;
                if (year_LeftmostTwo is not 13 and not 14)
                    return false;

                return true;
            });
    }
}