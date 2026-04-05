namespace BirthdayMaster.Application.Common;

/// <summary>
/// Calendar "today" in UTC for birthday logic (matches stored <see cref="DateTime"/> conventions).
/// </summary>
public static class UtcDate
{
    public static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow.Date);
}
