using BirthdayMaster.Application.Common;
using BirthdayMaster.Application.DTOs;
using BirthdayMaster.Application.Services;
using BirthdayMaster.Infrastructure.Data;
using BirthdayMaster.Infrastructure.Mapping;
using Microsoft.EntityFrameworkCore;

namespace BirthdayMaster.Infrastructure.Services;

public class ReminderSettingService : IReminderSettingService
{
    private readonly AppDbContext _db;
    private readonly EntityDtoMapper _mapper;

    public ReminderSettingService(AppDbContext db, EntityDtoMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<ReminderSettingDto> GetByPersonAsync(Guid personId, CancellationToken cancellationToken = default)
    {
        var setting = await _db.ReminderSettings.AsNoTracking()
            .FirstOrDefaultAsync(r => r.PersonId == personId, cancellationToken);
        if (setting is null)
            throw new NotFoundException($"Reminder settings for person '{personId}' were not found.");
        return _mapper.ToReminderSetting(setting);
    }

    public async Task<ReminderSettingDto> UpdateAsync(Guid personId, UpdateReminderSettingRequest request, CancellationToken cancellationToken = default)
    {
        var setting = await _db.ReminderSettings.FirstOrDefaultAsync(r => r.PersonId == personId, cancellationToken);
        if (setting is null)
            throw new NotFoundException($"Reminder settings for person '{personId}' were not found.");

        setting.Remind7DaysBefore = request.Remind7DaysBefore;
        setting.Remind3DaysBefore = request.Remind3DaysBefore;
        setting.Remind1DayBefore = request.Remind1DayBefore;
        setting.RemindOnBirthday = request.RemindOnBirthday;
        setting.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return _mapper.ToReminderSetting(setting);
    }
}
