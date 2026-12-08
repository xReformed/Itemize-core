using System.Security.Claims;
using Itemize.Api.Common;
using Itemize.Core.Common;
using Itemize.Core.Domain;
using Itemize.Core.Receipts;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Itemize.Api.Features.Receipts;

/// <summary>
/// GET /api/receipts?status=needs_review&amp;sort=date_desc&amp;page=1&amp;pageSize=10: a page of receipts.
/// Used by the dashboard's Recent Receipts table and, later, the Receipts page.
/// </summary>
public static class ListReceipts
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapGet("/", Handle).WithName(nameof(ListReceipts));

    private static async Task<Results<Ok<PagedResult<ReceiptListItem>>, ValidationProblem>> Handle(
        string? status, string? sort, int? page, int? pageSize, ClaimsPrincipal user, ReceiptQueries receipts,
        CancellationToken ct)
    {
        ReceiptStatus? wanted = null;
        if (!string.IsNullOrEmpty(status))
        {
            if (!EnumNames.TryParse<ReceiptStatus>(status, out var parsed)
                || parsed is not (ReceiptStatus.Processed or ReceiptStatus.NeedsReview))
            {
                return QueryParams.Invalid("status", "Use processed or needs_review.");
            }

            wanted = parsed;
        }

        var order = ReceiptSort.DateDesc;
        if (!string.IsNullOrEmpty(sort) && !EnumNames.TryParse(sort, out order))
        {
            return QueryParams.Invalid("sort", "Use date_desc, date_asc, total_desc, or total_asc.");
        }

        var result = await receipts.ListAsync(
            user.GetUserId(),
            wanted,
            order,
            page: Math.Max(page ?? 1, 1),
            pageSize: QueryParams.Limit(pageSize, fallback: 10, max: 100),
            ct);
        return TypedResults.Ok(result);
    }
}
