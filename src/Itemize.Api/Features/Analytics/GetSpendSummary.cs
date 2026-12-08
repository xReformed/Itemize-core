using System.Security.Claims;
using Itemize.Api.Common;
using Itemize.Core.Analytics;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Itemize.Api.Features.Analytics;

/// <summary>GET /api/analytics/summary?month=2026-12: the dashboard's Total Monthly Spend card.</summary>
public static class GetSpendSummary
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapGet("/summary", Handle).WithName(nameof(GetSpendSummary));

    private static async Task<Results<Ok<SpendSummary>, ValidationProblem>> Handle(
        string? month, ClaimsPrincipal user, DashboardAnalytics analytics, TimeProvider clock, CancellationToken ct)
    {
        if (!QueryParams.TryReadMonth(month, clock, out var m))
        {
            return QueryParams.InvalidMonth();
        }

        return TypedResults.Ok(await analytics.GetSpendSummaryAsync(user.GetUserId(), m, ct));
    }
}
