using Itemize.Core.Common;

namespace Itemize.Core.Tests.Common;

public class MonthTests
{
    [Theory]
    [InlineData("2026-12", true)]
    [InlineData("2026-1", false)]
    [InlineData("2026-13", false)]
    [InlineData("December", false)]
    [InlineData("", false)]
    public void TryParse_accepts_only_yyyy_MM(string text, bool expected) =>
        Assert.Equal(expected, Month.TryParse(text, out _));

    [Fact]
    public void Previous_crosses_into_last_year()
    {
        Assert.True(Month.TryParse("2026-01", out var january));

        Assert.Equal("2025-12", january.Previous.ToString());
    }

    [Fact]
    public void Contains_includes_the_first_and_last_day_only()
    {
        var february = Month.Of(2028, 2); // leap year

        Assert.True(february.Contains(new DateOnly(2028, 2, 1)));
        Assert.True(february.Contains(new DateOnly(2028, 2, 29)));
        Assert.False(february.Contains(new DateOnly(2028, 3, 1)));
        Assert.False(february.Contains(new DateOnly(2028, 1, 31)));
    }

    [Fact]
    public void Today_uses_Philippine_time()
    {
        // 17:30 UTC on Dec 31 is already Jan 1 in Manila.
        var clock = new FixedClock(new DateTimeOffset(2026, 12, 31, 17, 30, 0, TimeSpan.Zero));

        Assert.Equal(new DateOnly(2027, 1, 1), PhilippineTime.Today(clock));
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
