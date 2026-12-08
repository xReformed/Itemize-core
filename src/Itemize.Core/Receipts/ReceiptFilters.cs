using Itemize.Core.Common;
using Itemize.Core.Domain;

namespace Itemize.Core.Receipts;

public static class ReceiptFilters
{
    /// <summary>
    /// Receipts the AI has finished reading: these appear in lists and count toward spending.
    /// Ones still uploading, queued, processing, or failed do not. Every extracted receipt has a
    /// purchase date (the scan date when the printed one is unreadable, flagged DateUnreadable).
    /// </summary>
    public static IQueryable<Receipt> Extracted(this IQueryable<Receipt> receipts) =>
        receipts.Where(r =>
            (r.Status == ReceiptStatus.Processed || r.Status == ReceiptStatus.NeedsReview)
            && r.PurchaseDate != null);

    public static IQueryable<Receipt> OwnedBy(this IQueryable<Receipt> receipts, Guid userId) =>
        receipts.Where(r => r.UserId == userId);

    /// <summary>Purchased between the 1st of <paramref name="from"/> and the end of <paramref name="to"/>.</summary>
    public static IQueryable<Receipt> PurchasedBetween(this IQueryable<Receipt> receipts, Month from, Month to)
    {
        var (start, end) = (from.Start, to.End);
        return receipts.Where(r => r.PurchaseDate >= start && r.PurchaseDate < end);
    }
}
