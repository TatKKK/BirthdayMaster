namespace BirthdayMaster.Application.Services;

public class BirthdayCalculationService : IBirthdayCalculationService
{
    /// <summary>
    /// Calendar day for "this birthday in <paramref name="year"/>": Feb 29 → Feb 28 on non-leap years.
    /// </summary>
    public static DateOnly AnniversaryInYear(DateOnly birthDate, int year)
    {
        if (birthDate.Month == 2 && birthDate.Day == 29)
        {
            return DateTime.IsLeapYear(year)
                ? new DateOnly(year, 2, 29)
                : new DateOnly(year, 2, 28);
        }

        try
        {
            return new DateOnly(year, birthDate.Month, birthDate.Day);
        }
        catch (ArgumentOutOfRangeException)
        {
            var dim = DateTime.DaysInMonth(year, birthDate.Month);
            return new DateOnly(year, birthDate.Month, dim);
        }
    }

    public DateOnly GetNextBirthday(DateOnly birthDate, DateOnly today)
    {
        var thisYear = AnniversaryInYear(birthDate, today.Year);
        if (thisYear < today)
            return AnniversaryInYear(birthDate, today.Year + 1);
        return thisYear;
    }

    public int GetDaysUntilBirthday(DateOnly birthDate, DateOnly today)
    {
        var next = GetNextBirthday(birthDate, today);
        return next.DayNumber - today.DayNumber;
    }

    public int GetAgeTurning(DateOnly birthDate, DateOnly today)
    {
        var next = GetNextBirthday(birthDate, today);
        return next.Year - birthDate.Year;
    }

    public bool IsBirthdayToday(DateOnly birthDate, DateOnly today)
    {
        var anniversaryToday = AnniversaryInYear(birthDate, today.Year);
        return anniversaryToday == today;
    }

    public bool IsUpcomingWithinDays(DateOnly birthDate, DateOnly today, int withinDays)
    {
        if (withinDays < 0)
            return false;
        var days = GetDaysUntilBirthday(birthDate, today);
        return days >= 0 && days <= withinDays;
    }
}
