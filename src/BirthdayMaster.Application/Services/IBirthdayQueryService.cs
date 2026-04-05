using BirthdayMaster.Application.DTOs;

namespace BirthdayMaster.Application.Services;

public interface IBirthdayQueryService
{
    Task<IReadOnlyList<UpcomingBirthdayDto>> GetUpcomingAsync(int days, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UpcomingBirthdayDto>> GetTodayAsync(CancellationToken cancellationToken = default);
}
