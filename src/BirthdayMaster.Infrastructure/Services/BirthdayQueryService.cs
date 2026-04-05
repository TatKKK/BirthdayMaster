using BirthdayMaster.Application.Common;
using BirthdayMaster.Application.DTOs;
using BirthdayMaster.Application.Services;
using BirthdayMaster.Infrastructure.Data;
using BirthdayMaster.Infrastructure.Mapping;
using Microsoft.EntityFrameworkCore;

namespace BirthdayMaster.Infrastructure.Services;

public class BirthdayQueryService : IBirthdayQueryService
{
    private readonly AppDbContext _db;
    private readonly IBirthdayCalculationService _calc;
    private readonly EntityDtoMapper _mapper;

    public BirthdayQueryService(AppDbContext db, IBirthdayCalculationService calc, EntityDtoMapper mapper)
    {
        _db = db;
        _calc = calc;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<UpcomingBirthdayDto>> GetUpcomingAsync(int days, CancellationToken cancellationToken = default)
    {
        if (days < 0)
            days = 0;

        var persons = await _db.Persons.AsNoTracking().ToListAsync(cancellationToken);
        var today = UtcDate.Today;
        return persons
            .Where(p => _calc.IsUpcomingWithinDays(p.BirthDate, today, days))
            .OrderBy(p => _calc.GetDaysUntilBirthday(p.BirthDate, today))
            .ThenBy(p => p.BirthDate)
            .Select(p => _mapper.ToUpcomingBirthday(p, today))
            .ToList();
    }

    public async Task<IReadOnlyList<UpcomingBirthdayDto>> GetTodayAsync(CancellationToken cancellationToken = default)
    {
        var persons = await _db.Persons.AsNoTracking().ToListAsync(cancellationToken);
        var today = UtcDate.Today;
        return persons
            .Where(p => _calc.IsBirthdayToday(p.BirthDate, today))
            .OrderBy(p => p.LastName)
            .ThenBy(p => p.FirstName)
            .Select(p => _mapper.ToUpcomingBirthday(p, today))
            .ToList();
    }
}
