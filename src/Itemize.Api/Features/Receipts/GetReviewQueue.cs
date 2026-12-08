using System.Security.Claims;
using Itemize.Api.Common;
using Itemize.Core.Common;
using Itemize.Core.Receipts;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Itemize.Api.Features.Receipts;

/// <summary>GET /api/receipts/review-queue?limit=5: receipts needing review, plus this month's progress.</summary>
public static class GetReviewQueue
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapGet("/review-queue", Handle).WithName(nameof(GetReviewQueue));

    private static async Task<Ok<ReviewQueue>> Handle(
        int? limit, ClaimsPrincipal user, ReceiptQueries receipts, TimeProvider clock, CancellationToken ct)
    {
        var queue = await receipts.ReviewQueueAsync(
            user.GetUserId(),
            Month.Of(PhilippineTime.Today(clock)),
            QueryParams.Limit(limit, fallback: 5, max: 50),
            ct);
        return TypedResults.Ok(queue);
    }
}
