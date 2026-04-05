using BirthdayMaster.Application.Common;
using BirthdayMaster.Application.DTOs;

namespace BirthdayMaster.Application.Services;

public interface IPersonService
{
    Task<IReadOnlyList<PersonListDto>> GetAllAsync(PersonSortBy sortBy, CancellationToken cancellationToken = default);
    Task<PersonDetailsDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PersonDetailsDto> CreateAsync(CreatePersonRequest request, CancellationToken cancellationToken = default);
    Task<PersonDetailsDto> UpdateAsync(Guid id, UpdatePersonRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PersonListDto>> SearchAsync(string? term, PersonSortBy sortBy, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PersonListDto>> FilterAsync(string? category, int? month, PersonSortBy sortBy, CancellationToken cancellationToken = default);
}
