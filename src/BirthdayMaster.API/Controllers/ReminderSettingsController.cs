using BirthdayMaster.Application.DTOs;
using BirthdayMaster.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace BirthdayMaster.API.Controllers;

/// <summary>Per-person reminder toggles.</summary>
[Route("api/persons/{personId:guid}/reminder-settings")]
[Produces("application/json")]
[Tags("Reminder settings")]
public class ReminderSettingsController : BirthdayMasterApiController
{
    private readonly IReminderSettingService _reminders;

    public ReminderSettingsController(IReminderSettingService reminders)
    {
        _reminders = reminders;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ReminderSettingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReminderSettingDto>> Get(Guid personId, CancellationToken cancellationToken)
    {
        return Ok(await _reminders.GetByPersonAsync(personId, cancellationToken));
    }

    [HttpPut]
    [ProducesResponseType(typeof(ReminderSettingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReminderSettingDto>> Put(
        Guid personId,
        [FromBody] UpdateReminderSettingRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _reminders.UpdateAsync(personId, request, cancellationToken));
    }
}
