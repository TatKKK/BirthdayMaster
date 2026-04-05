namespace BirthdayMaster.Application.DTOs;

public class PersonListDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public int DaysUntilBirthday { get; set; }
    public int AgeTurning { get; set; }
    public bool IsBirthdayToday { get; set; }
}

public class PersonDetailsDto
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
    public int DaysUntilBirthday { get; set; }
    public int AgeTurning { get; set; }
    public bool IsBirthdayToday { get; set; }
    public IReadOnlyList<GiftIdeaDto> GiftIdeas { get; set; } = Array.Empty<GiftIdeaDto>();
    public ReminderSettingDto? ReminderSetting { get; set; }
}

public class CreatePersonRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Notes { get; set; }
    public string? FavoriteColor { get; set; }
}

public class UpdatePersonRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Notes { get; set; }
    public string? FavoriteColor { get; set; }
}
