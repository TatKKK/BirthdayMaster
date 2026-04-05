using BirthdayMaster.Application.DTOs;

namespace BirthdayMaster.Application.Services;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default);
}
