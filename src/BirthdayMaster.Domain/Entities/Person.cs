namespace BirthdayMaster.Domain.Entities;

/// <summary>
/// A person whose birthday is tracked by the application.
/// </summary>
public class Person
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Notes { get; set; }
    public string? FavoriteColor { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }

    public ICollection<GiftIdea> GiftIdeas { get; set; } = new List<GiftIdea>();
    public ReminderSetting? ReminderSetting { get; set; }
}
