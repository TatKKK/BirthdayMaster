namespace BirthdayMaster.API.Models;

/// <summary>
/// Consistent error envelope for clients (e.g. Angular): check HTTP status, read <see cref="Error"/> and optional field-level <see cref="Details"/>.
/// </summary>
public sealed class ApiErrorResponse
{
    public required string Error { get; init; }
    public required string Message { get; init; }
    public IReadOnlyDictionary<string, string[]>? Details { get; init; }
}
