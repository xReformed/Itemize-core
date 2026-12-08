using System.Security.Claims;
using Itemize.Api.Common;
using Itemize.Core.Analytics;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Itemize.Api.Features.Analytics;

/// <summary>GET /api/analytics/budget?month=2026-12: the Budget Left card.</summary>
public static class GetBudgetSummary
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapGet("/budget", Handle).WithName(nameof(GetBudgetSummary));

    private static async Task<Results<Ok<BudgetSummary>, ValidationProblem>> Handle(
        string? month, ClaimsPrincipal user, DashboardAnalytics analytics, TimeProvider clock, CancellationToken ct)
    {
        if (!QueryParams.TryReadMonth(month, clock, out var m))
        {
            return QueryParams.InvalidMonth();
        }

        return TypedResults.Ok(await analytics.GetBudgetSummaryAsync(user.GetUserId(), m, ct));
    }
}
