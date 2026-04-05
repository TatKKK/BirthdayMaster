using BirthdayMaster.Application.DTOs;

namespace BirthdayMaster.Application.Services;

public interface IReminderSettingService
{
    Task<ReminderSettingDto> GetByPersonAsync(Guid personId, CancellationToken cancellationToken = default);
    Task<ReminderSettingDto> UpdateAsync(Guid personId, UpdateReminderSettingRequest request, CancellationToken cancellationToken = default);
}
