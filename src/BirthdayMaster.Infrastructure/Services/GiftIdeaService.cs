using BirthdayMaster.Application.Common;
using BirthdayMaster.Application.DTOs;
using BirthdayMaster.Application.Services;
using BirthdayMaster.Domain.Entities;
using BirthdayMaster.Infrastructure.Data;
using BirthdayMaster.Infrastructure.Mapping;
using Microsoft.EntityFrameworkCore;

namespace BirthdayMaster.Infrastructure.Services;

public class GiftIdeaService : IGiftIdeaService
{
    private readonly AppDbContext _db;
    private readonly EntityDtoMapper _mapper;

    public GiftIdeaService(AppDbContext db, EntityDtoMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<GiftIdeaDto>> GetByPersonAsync(Guid personId, CancellationToken cancellationToken = default)
    {
        await EnsurePersonExistsAsync(personId, cancellationToken);
        var list = await _db.GiftIdeas.AsNoTracking()
            .Where(g => g.PersonId == personId)
            .OrderByDescending(g => g.CreatedAtUtc)
            .ToListAsync(cancellationToken);
        return list.Select(_mapper.ToGiftIdea).ToList();
    }

    public async Task<GiftIdeaDto> CreateAsync(Guid personId, CreateGiftIdeaRequest request, CancellationToken cancellationToken = default)
    {
        await EnsurePersonExistsAsync(personId, cancellationToken);
        var entity = new GiftIdea
        {
            Id = Guid.NewGuid(),
            PersonId = personId,
            Title = request.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            EstimatedPrice = request.EstimatedPrice,
            Link = string.IsNullOrWhiteSpace(request.Link) ? null : request.Link.Trim(),
            IsPurchased = request.IsPurchased,
            CreatedAtUtc = DateTime.UtcNow
        };
        _db.GiftIdeas.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return _mapper.ToGiftIdea(entity);
    }

    public async Task<GiftIdeaDto> UpdateAsync(Guid personId, Guid giftIdeaId, UpdateGiftIdeaRequest request, CancellationToken cancellationToken = default)
    {
        var entity = await _db.GiftIdeas.FirstOrDefaultAsync(g => g.Id == giftIdeaId && g.PersonId == personId, cancellationToken);
        if (entity is null)
            throw new NotFoundException($"Gift idea '{giftIdeaId}' was not found for this person.");

        entity.Title = request.Title.Trim();
        entity.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        entity.EstimatedPrice = request.EstimatedPrice;
        entity.Link = string.IsNullOrWhiteSpace(request.Link) ? null : request.Link.Trim();
        entity.IsPurchased = request.IsPurchased;
        await _db.SaveChangesAsync(cancellationToken);
        return _mapper.ToGiftIdea(entity);
    }

    public async Task DeleteAsync(Guid personId, Guid giftIdeaId, CancellationToken cancellationToken = default)
    {
        var entity = await _db.GiftIdeas.FirstOrDefaultAsync(g => g.Id == giftIdeaId && g.PersonId == personId, cancellationToken);
        if (entity is null)
            throw new NotFoundException($"Gift idea '{giftIdeaId}' was not found for this person.");
        _db.GiftIdeas.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsurePersonExistsAsync(Guid personId, CancellationToken cancellationToken)
    {
        var exists = await _db.Persons.AnyAsync(p => p.Id == personId, cancellationToken);
        if (!exists)
            throw new NotFoundException($"Person '{personId}' was not found.");
    }
}
