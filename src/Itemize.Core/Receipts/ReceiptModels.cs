using Itemize.Core.Domain;

namespace Itemize.Core.Receipts;

/// <summary>A receipt as lists show it. Matches the web app's <c>Receipt</c> type.</summary>
/// <param name="Merchant">Merchant name, or "Unknown merchant" when the AI couldn't read it.</param>
/// <param name="ItemCount">Purchased lines; discount lines don't count.</param>
/// <param name="Date">Purchase date as printed (or the scan date when unreadable).</param>
/// <param name="Total">Total in centavos; 0 when unreadable.</param>
/// <param name="Issues">Why the AI flagged it. Only present when the status is NeedsReview.</param>
/// <param name="ItemPreview">First few item names, for list previews and search.</param>
/// <param name="Note">The user's own note.</param>
public sealed record ReceiptListItem(
    Guid Id,
    string Merchant,
    Category Category,
    int ItemCount,
    DateOnly Date,
    long Total,
    ReceiptStatus Status,
    IReadOnlyList<ReviewIssue>? Issues,
    IReadOnlyList<string>? ItemPreview,
    string? Note);

/// <summary>Sort orders for receipt lists; "date_desc" etc. in the API.</summary>
public enum ReceiptSort
{
    DateDesc,
    DateAsc,
    TotalDesc,
    TotalAsc,
}

/// <summary>Receipts waiting for a human check, and how far this month's receipts are through review.</summary>
public sealed record ReviewQueue(IReadOnlyList<ReceiptListItem> Receipts, ReviewProgress Progress);

/// <summary>This month's receipts: <paramref name="Reviewed"/> of <paramref name="Total"/> need no more checking.</summary>
public sealed record ReviewProgress(int Reviewed, int Total);
