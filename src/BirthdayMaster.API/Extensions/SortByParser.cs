using BirthdayMaster.Application.Common;

namespace BirthdayMaster.API.Extensions;

public static class SortByParser
{
    /// <summary>Parses sortBy query values: nearestBirthday (default), createdDate.</summary>
    public static PersonSortBy ParsePersonSort(string? sortBy) =>
        sortBy?.Trim().ToLowerInvariant() switch
        {
            "createddate" or "created" => PersonSortBy.CreatedDate,
            _ => PersonSortBy.NearestBirthday
        };
}
