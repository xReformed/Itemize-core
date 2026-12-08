using System.Text.Json;

namespace Itemize.Core.Common;

/// <summary>How enums are written in the API: snake_case, e.g. NeedsReview → "needs_review".</summary>
public static class EnumNames
{
    public static readonly JsonNamingPolicy Policy = JsonNamingPolicy.SnakeCaseLower;

    public static string ToApi<T>(T value) where T : struct, Enum => Policy.ConvertName(value.ToString());

    /// <summary>Reads an API name such as "needs_review" (case-insensitive).</summary>
    public static bool TryParse<T>(string? text, out T value) where T : struct, Enum
    {
        foreach (var candidate in Enum.GetValues<T>())
        {
            if (string.Equals(ToApi(candidate), text, StringComparison.OrdinalIgnoreCase))
            {
                value = candidate;
                return true;
            }
        }

        value = default;
        return false;
    }
}
