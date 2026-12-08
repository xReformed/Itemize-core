using Itemize.Core.Common;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Itemize.Api.Common;

/// <summary>Reading and checking query-string parameters shared by several endpoints.</summary>
public static class QueryParams
{
    /// <summary>Reads ?month=yyyy-MM, defaulting to the current month in Philippine time.</summary>
    public static bool TryReadMonth(string? text, TimeProvider clock, out Month month)
    {
        if (string.IsNullOrEmpty(text))
        {
            month = Month.Of(PhilippineTime.Today(clock));
            return true;
        }

        return Month.TryParse(text, out month);
    }

    /// <summary>A positive count with a default and an upper limit.</summary>
    public static int Limit(int? value, int fallback, int max) => Math.Clamp(value ?? fallback, 1, max);

    public static ValidationProblem Invalid(string parameter, string message) =>
        TypedResults.ValidationProblem(new Dictionary<string, string[]> { [parameter] = [message] });

    public static ValidationProblem InvalidMonth() => Invalid("month", "Use yyyy-MM, e.g. 2026-12.");
}
