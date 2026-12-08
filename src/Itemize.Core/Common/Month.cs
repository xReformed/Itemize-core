using System.Globalization;

namespace Itemize.Core.Common;

/// <summary>A calendar month such as December 2026, written "2026-12" in the API.</summary>
public readonly record struct Month
{
    private Month(DateOnly start) => Start = start;

    /// <summary>The 1st of the month.</summary>
    public DateOnly Start { get; }

    /// <summary>The 1st of the next month, so a month is <c>Start &lt;= date &lt; End</c>.</summary>
    public DateOnly End => Start.AddMonths(1);

    public Month Previous => new(Start.AddMonths(-1));

    public static Month Of(DateOnly date) => new(new DateOnly(date.Year, date.Month, 1));

    public static Month Of(int year, int month) => new(new DateOnly(year, month, 1));

    /// <summary>Parses "yyyy-MM", e.g. "2026-12".</summary>
    public static bool TryParse(string? text, out Month month)
    {
        var ok = DateOnly.TryParseExact(
            text + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var start);
        month = ok ? new Month(start) : default;
        return ok;
    }

    public bool Contains(DateOnly date) => date >= Start && date < End;

    public override string ToString() => Start.ToString("yyyy-MM", CultureInfo.InvariantCulture);
}
