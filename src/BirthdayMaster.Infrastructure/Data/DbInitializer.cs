using BirthdayMaster.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BirthdayMaster.Infrastructure.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext db, CancellationToken cancellationToken = default)
    {
        await db.Database.MigrateAsync(cancellationToken);
        if (await db.Persons.AnyAsync(cancellationToken))
            return;

        var now = DateTime.UtcNow;
        var persons = BuildSeedPersons(now);
        db.Persons.AddRange(persons);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static List<Person> BuildSeedPersons(DateTime now)
    {
        var people = new List<(string First, string Last, DateOnly Birth, string Cat, string? Email)>
        {
            ("Emma", "Johnson", new DateOnly(1992, 1, 14), "Family", "emma.j@example.com"),
            ("Liam", "Smith", new DateOnly(1988, 2, 22), "Friends", "liam.s@example.com"),
            ("Olivia", "Brown", new DateOnly(1995, 3, 8), "Work", "olivia.b@example.com"),
            ("Noah", "Davis", new DateOnly(1990, 4, 5), "Partner", null),
            ("Ava", "Miller", new DateOnly(1987, 5, 19), "Family", "ava.m@example.com"),
            ("Ethan", "Wilson", new DateOnly(1993, 6, 30), "Friends", null),
            ("Sophia", "Moore", new DateOnly(1991, 7, 11), "Work", "sophia.m@example.com"),
            ("Mason", "Taylor", new DateOnly(1989, 8, 25), "Family", null),
            ("Isabella", "Anderson", new DateOnly(1994, 9, 3), "Friends", "isa.a@example.com"),
            ("James", "Thomas", new DateOnly(1986, 10, 17), "Work", null),
            ("Mia", "Jackson", new DateOnly(1996, 11, 28), "Partner", "mia.j@example.com"),
            ("Lucas", "White", new DateOnly(1992, 2, 29), "Friends", "lucas.w@example.com")
        };

        var result = new List<Person>();
        var giftTitles = new[]
        {
            "Book subscription", "Wireless earbuds", "Spa voucher", "Board game", "Coffee maker",
            "Photo frame", "Running shoes", "Cooking class", "Plant kit", "Concert tickets"
        };

        var rnd = new Random(42);
        for (var i = 0; i < people.Count; i++)
        {
            var p = people[i];
            var id = Guid.NewGuid();
            var person = new Person
            {
                Id = id,
                FirstName = p.First,
                LastName = p.Last,
                BirthDate = p.Birth,
                Category = p.Cat,
                Email = p.Email,
                Phone = $"+1-555-01{i:D2}-{(1000 + i):D4}",
                Notes = $"Seed person #{i + 1}",
                FavoriteColor = new[] { "Blue", "Green", "Red", "Teal", "Purple" }[i % 5],
                CreatedAtUtc = now.AddDays(-30 - i),
                UpdatedAtUtc = now.AddDays(-i)
            };

            person.ReminderSetting = new ReminderSetting
            {
                Id = Guid.NewGuid(),
                CreatedAtUtc = now,
                UpdatedAtUtc = now,
                Remind7DaysBefore = i % 3 == 0,
                Remind3DaysBefore = i % 2 == 0,
                Remind1DayBefore = true,
                RemindOnBirthday = i % 4 != 0
            };

            var giftCount = 1 + (i % 3);
            for (var g = 0; g < giftCount; g++)
            {
                var title = giftTitles[(i + g) % giftTitles.Length];
                person.GiftIdeas.Add(new GiftIdea
                {
                    Id = Guid.NewGuid(),
                    PersonId = id,
                    Title = title,
                    Description = $"Thoughtful idea for {p.First}",
                    EstimatedPrice = Math.Round((decimal)(rnd.NextDouble() * 120 + 15), 2),
                    Link = g == 0 ? "https://example.com/gift" : null,
                    IsPurchased = g == 0 && i % 5 == 0,
                    CreatedAtUtc = now.AddDays(-10 - g - i)
                });
            }

            result.Add(person);
        }

        return result;
    }
}
