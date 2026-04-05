using BirthdayMaster.Application.Common;
using BirthdayMaster.Application.DTOs;
using BirthdayMaster.Application.Services;
using BirthdayMaster.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BirthdayMaster.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _db;
    private readonly IBirthdayCalculationService _calc;

    public DashboardService(AppDbContext db, IBirthdayCalculationService calc)
    {
        _db = db;
        _calc = calc;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var persons = await _db.Persons.AsNoTracking().Include(p => p.ReminderSetting).ToListAsync(cancellationToken);
        var giftCount = await _db.GiftIdeas.AsNoTracking().CountAsync(cancellationToken);

        var today = UtcDate.Today;
        var birthdaysToday = persons.Count(p => _calc.IsBirthdayToday(p.BirthDate, today));
        // Next 7 calendar days after today (excludes today; "today" is reported separately).
        var in7 = persons.Count(p =>
        {
            var d = _calc.GetDaysUntilBirthday(p.BirthDate, today);
            return d is >= 1 and <= 7;
        });
        var inMonth = persons.Count(p => p.BirthDate.Month == today.Month);

        var remindersEnabled = persons.Count(p =>
            p.ReminderSetting is not null &&
            (p.ReminderSetting.Remind7DaysBefore ||
             p.ReminderSetting.Remind3DaysBefore ||
             p.ReminderSetting.Remind1DayBefore ||
             p.ReminderSetting.RemindOnBirthday));

        return new DashboardSummaryDto
        {
            BirthdaysToday = birthdaysToday,
            BirthdaysInNext7Days = in7,
            BirthdaysInCurrentMonth = inMonth,
            TotalPersons = persons.Count,
            TotalGiftIdeas = giftCount,
            RemindersEnabledCount = remindersEnabled
        };
    }
}
