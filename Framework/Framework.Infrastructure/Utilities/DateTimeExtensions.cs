using System.Globalization;

namespace Framework.Infrastructure.Utilities;

public static class DateTimeExtensions
{
    public static int Timestamp(this DateTime date)
    {
        PersianCalendar pc = new();
        return (pc.GetYear(date) * 10000) + (pc.GetMonth(date) * 100) + pc.GetDayOfMonth(date);
    }

    public static int Timestamp(this DateOnly date)
    {
        PersianCalendar pc = new();
        int year = pc.GetYear(date.ToDateTime(TimeOnly.MinValue));
        int month = pc.GetMonth(date.ToDateTime(TimeOnly.MinValue));
        int day = pc.GetDayOfMonth(date.ToDateTime(TimeOnly.MinValue));
        return (year * 10000) + (month * 100) + day;
    }

    public static int Timestamp(this DateTimeOffset date)
    {
        PersianCalendar pc = new();
        return
            (pc.GetYear(date.DateTime) * 10000) +
            (pc.GetMonth(date.DateTime) * 100) +
            pc.GetDayOfMonth(date.DateTime);
    }

    public static DateOnly Timestamp(this int date)
    {
        int year = date / 10000;
        int month = date / 100 % 100;
        int day = date % 100;

        PersianCalendar pc = new();
        return DateOnly.FromDateTime(new PersianCalendar().ToDateTime(year, month, day, 0, 0, 0, 0));
    }

    public static long FullTimestamp(this DateTime date)
    {
        PersianCalendar pc = new();
        return
            (pc.GetYear(date) * 10_000_000_000) +
            (pc.GetMonth(date) * 100_000_000) +
            (pc.GetDayOfMonth(date) * 1_000_000) +
            (pc.GetHour(date) * 10_000) +
            (pc.GetMinute(date) * 100) +
            pc.GetSecond(date);
    }
}