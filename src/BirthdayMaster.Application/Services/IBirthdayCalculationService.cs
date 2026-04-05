namespace BirthdayMaster.Application.Services;

/// <summary>
/// Pure birthday calendar calculations using <see cref="DateOnly"/> (calendar date, typically UTC "today").
/// Handles Feb 29 anniversaries on non-leap years as Feb 28.
/// </summary>
public interface IBirthdayCalculationService
{
    /// <summary>Returns the calendar date of the next occurrence of the birthday (on or after <paramref name="today"/>).</summary>
    DateOnly GetNextBirthday(DateOnly birthDate, DateOnly today);

    /// <summary>Whole days from <paramref name="today"/> until the next birthday (0 if today is the birthday).</summary>
    int GetDaysUntilBirthday(DateOnly birthDate, DateOnly today);

    /// <summary>Age the person will turn on their next birthday.</summary>
    int GetAgeTurning(DateOnly birthDate, DateOnly today);

    bool IsBirthdayToday(DateOnly birthDate, DateOnly today);

    /// <summary>True if the next birthday falls within the next <paramref name="withinDays"/> days (inclusive of today).</summary>
    bool IsUpcomingWithinDays(DateOnly birthDate, DateOnly today, int withinDays);
}
