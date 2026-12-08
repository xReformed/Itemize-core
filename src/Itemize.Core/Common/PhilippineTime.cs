namespace Itemize.Core.Common;

/// <summary>
/// The app's calendar. Receipts are dated in Philippine time (UTC+8, no daylight saving),
/// so "today" and "this month" are too, whatever timezone the server runs in.
/// </summary>
public static class PhilippineTime
{
    public static readonly TimeSpan Offset = TimeSpan.FromHours(8);

    public static DateOnly Today(TimeProvider clock) =>
        DateOnly.FromDateTime(clock.GetUtcNow().ToOffset(Offset).DateTime);
}
