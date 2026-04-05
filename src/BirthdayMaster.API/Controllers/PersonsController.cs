using BirthdayMaster.API.Extensions;
using BirthdayMaster.Application.DTOs;
using BirthdayMaster.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace BirthdayMaster.API.Controllers;

/// <summary>CRUD and listing for people you track.</summary>
[Route("api/[controller]")]
[Produces("application/json")]
[Tags("Persons")]
public class PersonsController : BirthdayMasterApiController
{
    private readonly IPersonService _persons;

    public PersonsController(IPersonService persons)
    {
        _persons = persons;
    }

    /// <summary>List all persons with optional sort (nearestBirthday or createdDate).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PersonListDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PersonListDto>>> GetAll(
        [FromQuery] string? sortBy,
        CancellationToken cancellationToken)
    {
        var sort = SortByParser.ParsePersonSort(sortBy);
        return Ok(await _persons.GetAllAsync(sort, cancellationToken));
    }

    /// <summary>Search by first or last name (contains, case-insensitive on supported databases).</summary>
    [HttpGet("search")]
    [ProducesResponseType(typeof(IReadOnlyList<PersonListDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PersonListDto>>> Search(
        [FromQuery] string? term,
        [FromQuery] string? sortBy,
        CancellationToken cancellationToken)
    {
        var sort = SortByParser.ParsePersonSort(sortBy);
        return Ok(await _persons.SearchAsync(term, sort, cancellationToken));
    }

    /// <summary>Filter by category and/or birth month (1–12).</summary>
    [HttpGet("filter")]
    [ProducesResponseType(typeof(IReadOnlyList<PersonListDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PersonListDto>>> Filter(
        [FromQuery] string? category,
        [FromQuery] int? month,
        [FromQuery] string? sortBy,
        CancellationToken cancellationToken)
    {
        var sort = SortByParser.ParsePersonSort(sortBy);
        return Ok(await _persons.FilterAsync(category, month, sort, cancellationToken));
    }

    /// <summary>Get one person with gift ideas and reminder settings.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PersonDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PersonDetailsDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await _persons.GetByIdAsync(id, cancellationToken));
    }

    /// <summary>Create a person (default reminder row is created).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(PersonDetailsDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PersonDetailsDto>> Create(
        [FromBody] CreatePersonRequest request,
        CancellationToken cancellationToken)
    {
        var created = await _persons.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Update a person.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(PersonDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PersonDetailsDto>> Update(
        Guid id,
        [FromBody] UpdatePersonRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _persons.UpdateAsync(id, request, cancellationToken));
    }

    /// <summary>Delete a person and related gift ideas / reminder settings.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _persons.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
