using Itemize.Core.Common;
using Itemize.Core.Data;
using Itemize.Core.Domain;
using Microsoft.EntityFrameworkCore;

namespace Itemize.Core.Receipts;

/// <summary>Read-only receipt lists for one user.</summary>
public sealed class ReceiptQueries(ItemizeDbContext db)
{
    public const string UnknownMerchant = "Unknown merchant";
    private const int PreviewLength = 4;

    /// <summary>A page of extracted receipts, optionally only those with <paramref name="status"/>.</summary>
    public async Task<PagedResult<ReceiptListItem>> ListAsync(
        Guid userId, ReceiptStatus? status, ReceiptSort sort, int page, int pageSize, CancellationToken ct)
    {
        var receipts = db.Receipts.AsNoTracking().OwnedBy(userId).Extracted();
        if (status is { } wanted)
        {
            receipts = receipts.Where(r => r.Status == wanted);
        }

        var total = await receipts.CountAsync(ct);

        var ordered = sort switch
        {
            ReceiptSort.DateAsc => receipts.OrderBy(r => r.PurchaseDate).ThenBy(r => r.CreatedAt),
            ReceiptSort.TotalDesc => receipts.OrderByDescending(r => r.Total).ThenByDescending(r => r.PurchaseDate),
            ReceiptSort.TotalAsc => receipts.OrderBy(r => r.Total).ThenByDescending(r => r.PurchaseDate),
            _ => receipts.OrderByDescending(r => r.PurchaseDate).ThenByDescending(r => r.CreatedAt),
        };

        var items = await ToListItemsAsync(ordered.Skip((page - 1) * pageSize).Take(pageSize), ct);
        return new PagedResult<ReceiptListItem>(items, total, page, pageSize);
    }

    /// <summary>
    /// The newest receipts needing review (from any month), plus progress for <paramref name="month"/>:
    /// a receipt counts as reviewed once nothing about it needs checking.
    /// </summary>
    public async Task<ReviewQueue> ReviewQueueAsync(Guid userId, Month month, int limit, CancellationToken ct)
    {
        var needingReview = db.Receipts.AsNoTracking().OwnedBy(userId).Extracted()
            .Where(r => r.Status == ReceiptStatus.NeedsReview)
            .OrderByDescending(r => r.PurchaseDate).ThenByDescending(r => r.CreatedAt)
            .Take(limit);

        var thisMonth = db.Receipts.AsNoTracking().OwnedBy(userId).Extracted().PurchasedBetween(month, month);
        var total = await thisMonth.CountAsync(ct);
        var reviewed = await thisMonth.CountAsync(r => r.Status == ReceiptStatus.Processed, ct);

        return new ReviewQueue(await ToListItemsAsync(needingReview, ct), new ReviewProgress(reviewed, total));
    }

    private static async Task<List<ReceiptListItem>> ToListItemsAsync(IQueryable<Receipt> receipts, CancellationToken ct)
    {
        var rows = await receipts
            .Select(r => new
            {
                r.Id,
                r.MerchantName,
                r.Category,
                r.PurchaseDate,
                r.Total,
                r.Status,
                r.ReviewIssues,
                r.Notes,
                ItemCount = r.LineItems.Count(li => li.Kind == LineItemKind.Item),
                Preview = r.LineItems
                    .Where(li => li.Kind == LineItemKind.Item)
                    .OrderBy(li => li.Position)
                    .Select(li => li.Name ?? li.PrintedText)
                    .Take(PreviewLength)
                    .ToList(),
            })
            .ToListAsync(ct);

        return rows
            .Select(r => new ReceiptListItem(
                r.Id,
                r.MerchantName ?? UnknownMerchant,
                r.Category ?? Category.Other,
                r.ItemCount,
                r.PurchaseDate!.Value, // Extracted() guarantees a date
                r.Total ?? 0,
                r.Status,
                r.Status == ReceiptStatus.NeedsReview ? r.ReviewIssues : null,
                r.Preview.Count > 0 ? r.Preview : null,
                r.Notes))
            .ToList();
    }
}
