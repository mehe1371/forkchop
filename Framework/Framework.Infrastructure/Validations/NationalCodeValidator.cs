using FluentValidation;

namespace Framework.Infrastructure.Validations;

public static class NationalCodeValidator
{
    public static IRuleBuilderOptions<T, string> ValidNationalCode<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder.Must(code =>
        {
            if (string.IsNullOrEmpty(code))
                return true;

            if (code.Length != 10 || !code.All(char.IsDigit))
                return false;

            if (new string[] { "0000000000", "1111111111", "2222222222", "3333333333", "4444444444", "5555555555", "6666666666", "7777777777", "8888888888", "9999999999" }.Contains(code))
                return false;

            int c = int.Parse(code.Substring(9, 1));
            int s = 0;

            for (int i = 0; i < 9; i++)
                s += int.Parse(code.Substring(i, 1)) * (10 - i);

            s = s % 11;

            if ((s < 2 && c == s) || (s >= 2 && c == (11 - s)))
                return true;
            else
                return false;
        });
    }
}