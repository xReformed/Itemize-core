using System.Security.Claims;
using Itemize.Api.Common;
using Itemize.Core.Analytics;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Itemize.Api.Features.Analytics;

/// <summary>GET /api/analytics/top-items?month=2026-12&amp;limit=5: biggest spends by item, highest first.</summary>
public static class GetTopItems
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapGet("/top-items", Handle).WithName(nameof(GetTopItems));

    private static async Task<Results<Ok<IReadOnlyList<TopItem>>, ValidationProblem>> Handle(
        string? month, int? limit, ClaimsPrincipal user, DashboardAnalytics analytics, TimeProvider clock,
        CancellationToken ct)
    {
        if (!QueryParams.TryReadMonth(month, clock, out var m))
        {
            return QueryParams.InvalidMonth();
        }

        var items = await analytics.GetTopItemsAsync(
            user.GetUserId(), m, QueryParams.Limit(limit, fallback: 5, max: 50), ct);
        return TypedResults.Ok(items);
    }
}
