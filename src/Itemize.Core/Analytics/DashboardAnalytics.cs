using Itemize.Core.Common;
using Itemize.Core.Data;
using Itemize.Core.Domain;
using Itemize.Core.Receipts;
using Microsoft.EntityFrameworkCore;

namespace Itemize.Core.Analytics;

/// <summary>
/// The dashboard's figures for one user. Each method loads just the rows it needs, then
/// <see cref="SpendingCalculations"/> does the arithmetic.
/// </summary>
public sealed class DashboardAnalytics(ItemizeDbContext db)
{
    public async Task<SpendSummary> GetSpendSummaryAsync(Guid userId, Month month, CancellationToken ct)
    {
        var receipts = await LoadSpendAsync(userId, month.Previous, month, ct);
        var needsReview = await Receipts(userId).CountAsync(r => r.Status == ReceiptStatus.NeedsReview, ct);
        return SpendingCalculations.Summarize(receipts, month, needsReview);
    }

    public async Task<IReadOnlyList<MonthlySpending>> GetSpendingHistoryAsync(Guid userId, int year, CancellationToken ct)
    {
        var receipts = await LoadSpendAsync(userId, Month.Of(year, 1), Month.Of(year, 12), ct);
        return SpendingCalculations.SpendingByMonth(receipts, year);
    }

    public async Task<BudgetSummary> GetBudgetSummaryAsync(Guid userId, Month month, CancellationToken ct)
    {
        var budget = await db.Users
            .Where(u => u.Id == userId)
            .Select(u => u.MonthlyBudget)
            .FirstOrDefaultAsync(ct);

        var thisMonth = Receipts(userId).PurchasedBetween(month, month);
        var spent = await thisMonth.SumAsync(r => r.Total ?? 0, ct);
        var items = await thisMonth
            .SelectMany(r => r.LineItems)
            .CountAsync(li => li.Kind == LineItemKind.Item, ct);

        return new BudgetSummary(budget, spent, items);
    }

    public async Task<IReadOnlyList<TopItem>> GetTopItemsAsync(Guid userId, Month month, int limit, CancellationToken ct)
    {
        var rows = await Receipts(userId)
            .PurchasedBetween(month.Previous, month)
            .SelectMany(
                r => r.LineItems.Where(li => li.Kind == LineItemKind.Item),
                (r, li) => new
                {
                    li.ReceiptId,
                    r.PurchaseDate,
                    r.MerchantName,
                    li.Name,
                    li.PrintedText,
                    li.Category,
                    ReceiptCategory = r.Category,
                    li.Quantity,
                    li.UnitPrice,
                    li.Amount,
                })
            .ToListAsync(ct);

        var purchases = rows.Select(x => new ItemPurchase(
            x.ReceiptId,
            x.PurchaseDate!.Value,
            x.MerchantName ?? ReceiptQueries.UnknownMerchant,
            x.Name ?? x.PrintedText,
            x.Category ?? x.ReceiptCategory ?? Category.Other,
            x.Quantity,
            x.UnitPrice,
            x.Amount));

        return SpendingCalculations.TopItems(purchases, month, limit);
    }

    private IQueryable<Receipt> Receipts(Guid userId) =>
        db.Receipts.AsNoTracking().OwnedBy(userId).Extracted();

    private async Task<List<ReceiptSpend>> LoadSpendAsync(Guid userId, Month from, Month to, CancellationToken ct)
    {
        var rows = await Receipts(userId)
            .PurchasedBetween(from, to)
            .Select(r => new { r.PurchaseDate, r.MerchantName, r.Category, r.Total })
            .ToListAsync(ct);

        return rows
            .Select(r => new ReceiptSpend(
                r.PurchaseDate!.Value,
                r.MerchantName ?? ReceiptQueries.UnknownMerchant,
                r.Category ?? Category.Other,
                r.Total))
            .ToList();
    }
}
