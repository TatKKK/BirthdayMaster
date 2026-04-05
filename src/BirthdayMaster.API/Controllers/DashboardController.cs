using BirthdayMaster.Application.DTOs;
using BirthdayMaster.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace BirthdayMaster.API.Controllers;

/// <summary>Aggregated counts for the home dashboard.</summary>
[Route("api/[controller]")]
[Produces("application/json")]
[Tags("Dashboard")]
public class DashboardController : BirthdayMasterApiController
{
    private readonly IDashboardService _dashboard;

    public DashboardController(IDashboardService dashboard)
    {
        _dashboard = dashboard;
    }

    [HttpGet("summary")]
    [ProducesResponseType(typeof(DashboardSummaryDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardSummaryDto>> Summary(CancellationToken cancellationToken)
    {
        return Ok(await _dashboard.GetSummaryAsync(cancellationToken));
    }
}
