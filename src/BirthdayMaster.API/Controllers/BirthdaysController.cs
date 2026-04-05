using BirthdayMaster.Application.DTOs;
using BirthdayMaster.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace BirthdayMaster.API.Controllers;

/// <summary>Upcoming and today's birthdays with computed fields.</summary>
[Route("api/[controller]")]
[Produces("application/json")]
[Tags("Birthdays")]
public class BirthdaysController : BirthdayMasterApiController
{
    private readonly IBirthdayQueryService _birthdays;

    public BirthdaysController(IBirthdayQueryService birthdays)
    {
        _birthdays = birthdays;
    }

    /// <summary>Birthdays in the next N days (includes today), sorted by nearest first.</summary>
    [HttpGet("upcoming")]
    [ProducesResponseType(typeof(IReadOnlyList<UpcomingBirthdayDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UpcomingBirthdayDto>>> Upcoming(
        [FromQuery] int days = 30,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _birthdays.GetUpcomingAsync(days, cancellationToken));
    }

    /// <summary>People whose birthday is today (UTC calendar date).</summary>
    [HttpGet("today")]
    [ProducesResponseType(typeof(IReadOnlyList<UpcomingBirthdayDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UpcomingBirthdayDto>>> Today(CancellationToken cancellationToken)
    {
        return Ok(await _birthdays.GetTodayAsync(cancellationToken));
    }
}
