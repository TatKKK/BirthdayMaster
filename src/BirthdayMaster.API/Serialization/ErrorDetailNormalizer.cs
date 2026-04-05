namespace BirthdayMaster.API.Serialization;

/// <summary>
/// Normalizes validation keys for predictable client handling (camelCase, strips ASP.NET / JSON path noise).
/// </summary>
public static class ErrorDetailNormalizer
{
    public static IReadOnlyDictionary<string, string[]>? Normalize(IReadOnlyDictionary<string, string[]>? details)
    {
        if (details is null || details.Count == 0)
            return details;

        var merged = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        foreach (var kv in details)
        {
            var key = ToCamelCase(StripBindingPrefix(kv.Key));
            if (!merged.TryGetValue(key, out var list))
            {
                list = [];
                merged[key] = list;
            }

            list.AddRange(kv.Value);
        }

        return merged.ToDictionary(
            x => x.Key,
            x => x.Value.ToArray(),
            StringComparer.Ordinal);
    }

    private static string StripBindingPrefix(string key)
    {
        key = key.Trim();
        if (key.StartsWith("$.", StringComparison.Ordinal))
            key = key[2..];

        var idx = key.LastIndexOf('.');
        if (idx >= 0 && idx < key.Length - 1)
            key = key[(idx + 1)..];

        idx = key.IndexOf('[');
        if (idx >= 0)
            key = key[..idx];

        return key.Trim();
    }

    private static string ToCamelCase(string name)
    {
        if (string.IsNullOrEmpty(name))
            return name;
        if (name.Length == 1)
            return name.ToLowerInvariant();
        return char.ToLowerInvariant(name[0]) + name[1..];
    }
}
