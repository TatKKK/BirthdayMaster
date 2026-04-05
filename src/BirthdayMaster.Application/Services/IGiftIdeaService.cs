using BirthdayMaster.Application.DTOs;

namespace BirthdayMaster.Application.Services;

public interface IGiftIdeaService
{
    Task<IReadOnlyList<GiftIdeaDto>> GetByPersonAsync(Guid personId, CancellationToken cancellationToken = default);
    Task<GiftIdeaDto> CreateAsync(Guid personId, CreateGiftIdeaRequest request, CancellationToken cancellationToken = default);
    Task<GiftIdeaDto> UpdateAsync(Guid personId, Guid giftIdeaId, UpdateGiftIdeaRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid personId, Guid giftIdeaId, CancellationToken cancellationToken = default);
}
