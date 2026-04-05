using BirthdayMaster.Application.DTOs;
using BirthdayMaster.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace BirthdayMaster.API.Controllers;

/// <summary>Gift ideas for a specific person.</summary>
[Route("api/persons/{personId:guid}/gift-ideas")]
[Produces("application/json")]
[Tags("Gift ideas")]
public class GiftIdeasController : BirthdayMasterApiController
{
    private readonly IGiftIdeaService _giftIdeas;

    public GiftIdeasController(IGiftIdeaService giftIdeas)
    {
        _giftIdeas = giftIdeas;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<GiftIdeaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<GiftIdeaDto>>> List(Guid personId, CancellationToken cancellationToken)
    {
        return Ok(await _giftIdeas.GetByPersonAsync(personId, cancellationToken));
    }

    [HttpPost]
    [ProducesResponseType(typeof(GiftIdeaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GiftIdeaDto>> Create(
        Guid personId,
        [FromBody] CreateGiftIdeaRequest request,
        CancellationToken cancellationToken)
    {
        var created = await _giftIdeas.CreateAsync(personId, request, cancellationToken);
        return CreatedAtAction(nameof(List), new { personId }, created);
    }

    [HttpPut("{giftIdeaId:guid}")]
    [ProducesResponseType(typeof(GiftIdeaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GiftIdeaDto>> Update(
        Guid personId,
        Guid giftIdeaId,
        [FromBody] UpdateGiftIdeaRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _giftIdeas.UpdateAsync(personId, giftIdeaId, request, cancellationToken));
    }

    [HttpDelete("{giftIdeaId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid personId, Guid giftIdeaId, CancellationToken cancellationToken)
    {
        await _giftIdeas.DeleteAsync(personId, giftIdeaId, cancellationToken);
        return NoContent();
    }
}
