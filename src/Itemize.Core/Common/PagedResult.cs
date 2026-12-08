namespace Itemize.Core.Common;

/// <summary>One page of a list, e.g. GET /api/receipts?page=2&amp;pageSize=10.</summary>
/// <param name="Items">This page's items.</param>
/// <param name="Total">Matches across all pages, for "Showing 11–20 of 58".</param>
/// <param name="Page">1-based page number.</param>
/// <param name="PageSize">Items per page.</param>
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Total, int Page, int PageSize);
