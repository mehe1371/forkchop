using FluentValidation;
using System.Globalization;

namespace Framework.Infrastructure.Validations;

public static class DateValidator
{
    public static IRuleBuilderOptions<T, int?> ValidDate<T>(this IRuleBuilder<T, int?> ruleBuilder)
    {
        return ruleBuilder
            .Must(date =>
            {
                if (!date.HasValue)
                    return true;

                if (date.Value > 99999999 || date.Value < 10000000)
                    return false;

                int day = date.Value % 100;
                int month = date.Value / 100 % 100;
                int year = date.Value / 10000;

                if (month < 1 || month > 12)
                    return false;

                var calendar = new PersianCalendar();
                if (day < 1 || day > calendar.GetDaysInMonth(year, month))
                    return false;

                return true;
            });
    }

    public static IRuleBuilderOptions<T, int> ValidDate<T>(this IRuleBuilder<T, int> ruleBuilder)
    {
        return ruleBuilder
            .Must(date =>
            {
                if (date > 99999999 || date < 10000000)
                    return false;

                int day = date % 100;
                int month = date / 100 % 100;
                int year = date / 10000;

                if (month < 1 || month > 12)
                    return false;

                var calendar = new PersianCalendar();
                if (day < 1 || day > calendar.GetDaysInMonth(year, month))
                    return false;

                return true;
            });
    }
}