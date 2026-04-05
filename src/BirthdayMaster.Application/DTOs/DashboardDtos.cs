namespace BirthdayMaster.Application.DTOs;

public class DashboardSummaryDto
{
    public int BirthdaysToday { get; set; }
    public int BirthdaysInNext7Days { get; set; }
    public int BirthdaysInCurrentMonth { get; set; }
    public int TotalPersons { get; set; }
    public int TotalGiftIdeas { get; set; }
    public int RemindersEnabledCount { get; set; }
}

public class UpcomingBirthdayDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public string Category { get; set; } = string.Empty;
    public int AgeTurning { get; set; }
    public int DaysUntilBirthday { get; set; }
}
