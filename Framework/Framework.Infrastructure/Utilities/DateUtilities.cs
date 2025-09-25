using System.Globalization;

namespace Framework.Infrastructure.Utilities;

public static class DateUtilities
{
    public static long GetTimestamp(int OffsetMonths = 0, int OffsetDays = 0, int OffsetHours = 0, int OffsetMinutes = 0)
    {
        PersianCalendar pc = new PersianCalendar();
        DateTime now = DateTime.Now
            .AddMonths(OffsetMonths)
            .AddDays(OffsetDays)
            .AddHours(OffsetHours)
            .AddHours(OffsetMinutes);

        return long.Parse($"{pc.GetYear(now):D4}{pc.GetMonth(now):D2}{pc.GetDayOfMonth(now):D2}{now.Hour:D2}{now.Minute:D2}{now.Second:D2}{now.Millisecond:D3}");
    }

    public static int GetDate(int OffsetMonths = 0, int OffsetDays = 0)
    {
        PersianCalendar pc = new PersianCalendar();
        DateTime now = DateTime.Now
            .AddMonths(OffsetMonths)
            .AddDays(OffsetDays);

        return int.Parse($"{pc.GetYear(now):D4}{pc.GetMonth(now):D2}{pc.GetDayOfMonth(now):D2}");
    }

    public static short GetYear()
    {
        PersianCalendar pc = new PersianCalendar();
        return (short)pc.GetYear(DateTime.Now);
    }
}