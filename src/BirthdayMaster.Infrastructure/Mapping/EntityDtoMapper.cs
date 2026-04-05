using BirthdayMaster.Application.DTOs;
using BirthdayMaster.Application.Services;
using BirthdayMaster.Domain.Entities;

namespace BirthdayMaster.Infrastructure.Mapping;

/// <summary>
/// Maps domain entities to API DTOs (single place for shape and naming).
/// </summary>
public sealed class EntityDtoMapper(IBirthdayCalculationService calc)
{
    public PersonListDto ToPersonList(Person person, DateOnly today) => new()
    {
        Id = person.Id,
        FullName = FormatFullName(person.FirstName, person.LastName),
        BirthDate = person.BirthDate,
        Category = person.Category,
        Email = person.Email,
        Phone = person.Phone,
        DaysUntilBirthday = calc.GetDaysUntilBirthday(person.BirthDate, today),
        AgeTurning = calc.GetAgeTurning(person.BirthDate, today),
        IsBirthdayToday = calc.IsBirthdayToday(person.BirthDate, today)
    };

    public PersonDetailsDto ToPersonDetails(Person person, DateOnly today) => new()
    {
        Id = person.Id,
        FirstName = person.FirstName,
        LastName = person.LastName,
        BirthDate = person.BirthDate,
        Category = person.Category,
        Email = person.Email,
        Phone = person.Phone,
        Notes = person.Notes,
        FavoriteColor = person.FavoriteColor,
        CreatedAtUtc = person.CreatedAtUtc,
        UpdatedAtUtc = person.UpdatedAtUtc,
        DaysUntilBirthday = calc.GetDaysUntilBirthday(person.BirthDate, today),
        AgeTurning = calc.GetAgeTurning(person.BirthDate, today),
        IsBirthdayToday = calc.IsBirthdayToday(person.BirthDate, today),
        GiftIdeas = person.GiftIdeas.OrderByDescending(g => g.CreatedAtUtc).Select(ToGiftIdea).ToList(),
        ReminderSetting = person.ReminderSetting is null ? null : ToReminderSetting(person.ReminderSetting)
    };

    public UpcomingBirthdayDto ToUpcomingBirthday(Person person, DateOnly today) => new()
    {
        Id = person.Id,
        FullName = FormatFullName(person.FirstName, person.LastName),
        BirthDate = person.BirthDate,
        Category = person.Category,
        AgeTurning = calc.GetAgeTurning(person.BirthDate, today),
        DaysUntilBirthday = calc.GetDaysUntilBirthday(person.BirthDate, today)
    };

    public GiftIdeaDto ToGiftIdea(GiftIdea g) => new()
    {
        Id = g.Id,
        PersonId = g.PersonId,
        Title = g.Title,
        Description = g.Description,
        EstimatedPrice = g.EstimatedPrice,
        Link = g.Link,
        IsPurchased = g.IsPurchased,
        CreatedAtUtc = g.CreatedAtUtc
    };

    public ReminderSettingDto ToReminderSetting(ReminderSetting r) => new()
    {
        Id = r.Id,
        PersonId = r.PersonId,
        Remind7DaysBefore = r.Remind7DaysBefore,
        Remind3DaysBefore = r.Remind3DaysBefore,
        Remind1DayBefore = r.Remind1DayBefore,
        RemindOnBirthday = r.RemindOnBirthday,
        CreatedAtUtc = r.CreatedAtUtc,
        UpdatedAtUtc = r.UpdatedAtUtc
    };

    private static string FormatFullName(string firstName, string lastName) =>
        $"{firstName} {lastName}".Trim();
}
