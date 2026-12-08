using System.Security.Claims;
using Itemize.Api.Common;
using Itemize.Core.Analytics;
using Itemize.Core.Common;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Itemize.Api.Features.Analytics;

/// <summary>GET /api/analytics/spending-history?year=2026: each month's spend by category, for the chart.</summary>
public static class GetSpendingHistory
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapGet("/spending-history", Handle).WithName(nameof(GetSpendingHistory));

    private static async Task<Results<Ok<IReadOnlyList<MonthlySpending>>, ValidationProblem>> Handle(
        int? year, ClaimsPrincipal user, DashboardAnalytics analytics, TimeProvider clock, CancellationToken ct)
    {
        var y = year ?? PhilippineTime.Today(clock).Year;
        if (y is < 2000 or > 2100)
        {
            return QueryParams.Invalid("year", "Use a year between 2000 and 2100.");
        }

        return TypedResults.Ok(await analytics.GetSpendingHistoryAsync(user.GetUserId(), y, ct));
    }
}
