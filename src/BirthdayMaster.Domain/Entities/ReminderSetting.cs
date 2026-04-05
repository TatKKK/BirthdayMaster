namespace BirthdayMaster.Domain.Entities;

public class ReminderSetting
{
    public Guid Id { get; set; }
    public Guid PersonId { get; set; }
    public bool Remind7DaysBefore { get; set; }
    public bool Remind3DaysBefore { get; set; }
    public bool Remind1DayBefore { get; set; }
    public bool RemindOnBirthday { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }

    public Person Person { get; set; } = null!;
}
