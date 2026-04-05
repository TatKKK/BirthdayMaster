using BirthdayMaster.Application.Common;
using BirthdayMaster.Application.DTOs;
using BirthdayMaster.Application.Services;
using BirthdayMaster.Domain.Entities;
using BirthdayMaster.Infrastructure.Data;
using BirthdayMaster.Infrastructure.Mapping;
using Microsoft.EntityFrameworkCore;

namespace BirthdayMaster.Infrastructure.Services;

public class PersonService : IPersonService
{
    private readonly AppDbContext _db;
    private readonly IBirthdayCalculationService _calc;
    private readonly EntityDtoMapper _mapper;

    public PersonService(AppDbContext db, IBirthdayCalculationService calc, EntityDtoMapper mapper)
    {
        _db = db;
        _calc = calc;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<PersonListDto>> GetAllAsync(PersonSortBy sortBy, CancellationToken cancellationToken = default)
    {
        var list = await _db.Persons.AsNoTracking().ToListAsync(cancellationToken);
        return OrderAndProject(list, sortBy, UtcDate.Today);
    }

    public async Task<PersonDetailsDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var person = await _db.Persons
            .AsNoTracking()
            .Include(p => p.GiftIdeas)
            .Include(p => p.ReminderSetting)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (person is null)
            throw new NotFoundException($"Person '{id}' was not found.");
        return _mapper.ToPersonDetails(person, UtcDate.Today);
    }

    public async Task<PersonDetailsDto> CreateAsync(CreatePersonRequest request, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var person = new Person
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            BirthDate = request.BirthDate,
            Category = request.Category.Trim(),
            Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
            Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
            Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
            FavoriteColor = string.IsNullOrWhiteSpace(request.FavoriteColor) ? null : request.FavoriteColor.Trim(),
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
        person.ReminderSetting = new ReminderSetting
        {
            Id = Guid.NewGuid(),
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
        _db.Persons.Add(person);
        await _db.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(person.Id, cancellationToken);
    }

    public async Task<PersonDetailsDto> UpdateAsync(Guid id, UpdatePersonRequest request, CancellationToken cancellationToken = default)
    {
        var person = await _db.Persons
            .Include(p => p.GiftIdeas)
            .Include(p => p.ReminderSetting)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (person is null)
            throw new NotFoundException($"Person '{id}' was not found.");

        person.FirstName = request.FirstName.Trim();
        person.LastName = request.LastName.Trim();
        person.BirthDate = request.BirthDate;
        person.Category = request.Category.Trim();
        person.Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim();
        person.Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();
        person.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
        person.FavoriteColor = string.IsNullOrWhiteSpace(request.FavoriteColor) ? null : request.FavoriteColor.Trim();
        person.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);
        return _mapper.ToPersonDetails(person, UtcDate.Today);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var person = await _db.Persons.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (person is null)
            throw new NotFoundException($"Person '{id}' was not found.");
        _db.Persons.Remove(person);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PersonListDto>> SearchAsync(string? term, PersonSortBy sortBy, CancellationToken cancellationToken = default)
    {
        var query = _db.Persons.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(term))
        {
            var t = term.Trim();
            // Contains maps to a literal match (no wildcard semantics from user input).
            query = query.Where(p => p.FirstName.Contains(t) || p.LastName.Contains(t));
        }

        var list = await query.ToListAsync(cancellationToken);
        return OrderAndProject(list, sortBy, UtcDate.Today);
    }

    public async Task<IReadOnlyList<PersonListDto>> FilterAsync(string? category, int? month, PersonSortBy sortBy, CancellationToken cancellationToken = default)
    {
        if (month is < 1 or > 12)
            throw new BadRequestAppException("Month must be between 1 and 12 when provided.");

        var query = _db.Persons.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(category))
        {
            var c = category.Trim().ToLowerInvariant();
            query = query.Where(p => p.Category.ToLower() == c);
        }

        if (month.HasValue)
            query = query.Where(p => p.BirthDate.Month == month.Value);

        var list = await query.ToListAsync(cancellationToken);
        return OrderAndProject(list, sortBy, UtcDate.Today);
    }

    private IReadOnlyList<PersonListDto> OrderAndProject(List<Person> list, PersonSortBy sortBy, DateOnly today)
    {
        IEnumerable<Person> ordered = sortBy switch
        {
            PersonSortBy.CreatedDate => list.OrderByDescending(p => p.CreatedAtUtc),
            _ => list.OrderBy(p => _calc.GetDaysUntilBirthday(p.BirthDate, today)).ThenBy(p => p.BirthDate)
        };
        return ordered.Select(p => _mapper.ToPersonList(p, today)).ToList();
    }
}
