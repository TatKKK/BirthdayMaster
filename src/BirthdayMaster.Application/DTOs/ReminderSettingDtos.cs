namespace BirthdayMaster.Application.DTOs;

public class ReminderSettingDto
{
    public Guid Id { get; set; }
    public Guid PersonId { get; set; }
    public bool Remind7DaysBefore { get; set; }
    public bool Remind3DaysBefore { get; set; }
    public bool Remind1DayBefore { get; set; }
    public bool RemindOnBirthday { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}

public class UpdateReminderSettingRequest
{
    public bool Remind7DaysBefore { get; set; }
    public bool Remind3DaysBefore { get; set; }
    public bool Remind1DayBefore { get; set; }
    public bool RemindOnBirthday { get; set; }
}
