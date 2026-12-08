using Itemize.Core.Common;
using Itemize.Core.Domain;

namespace Itemize.Core.Analytics;

/// <summary>The dashboard's arithmetic, kept free of database access so it can be unit-tested.</summary>
public static class SpendingCalculations
{
    /// <param name="receipts">Receipts from <paramref name="month"/> and the month before.</param>
    public static SpendSummary Summarize(IEnumerable<ReceiptSpend> receipts, Month month, int needsReviewCount)
    {
        var all = receipts.ToList();
        var current = all.Where(r => month.Contains(r.Date)).ToList();
        var previous = all.Where(r => month.Previous.Contains(r.Date));

        // A receipt whose total couldn't be read can't be the highest or lowest.
        var withTotals = current.Where(r => r.Total is not null).ToList();
        var highest = withTotals.OrderByDescending(r => r.Total).ThenBy(r => r.Date).FirstOrDefault();
        var lowest = withTotals.OrderBy(r => r.Total).ThenBy(r => r.Date).FirstOrDefault();

        return new SpendSummary(
            MonthTotal: SumTotals(current),
            PreviousMonthTotal: SumTotals(previous),
            ReceiptCount: current.Count,
            Highest: highest is null ? null : new MerchantTotal(highest.Merchant, highest.Total!.Value),
            Lowest: lowest is null ? null : new MerchantTotal(lowest.Merchant, lowest.Total!.Value),
            NeedsReviewCount: needsReviewCount);
    }

    /// <summary>All 12 months of <paramref name="year"/>, each with every category (0 when unused).</summary>
    public static IReadOnlyList<MonthlySpending> SpendingByMonth(IEnumerable<ReceiptSpend> receipts, int year)
    {
        var totals = receipts
            .Where(r => r.Date.Year == year)
            .GroupBy(r => (r.Date.Month, r.Category))
            .ToDictionary(g => g.Key, g => SumTotals(g));

        return Enumerable.Range(1, 12)
            .Select(month => new MonthlySpending(
                Month.Of(year, month).ToString(),
                Enum.GetValues<Category>().ToDictionary(
                    EnumNames.ToApi,
                    category => totals.GetValueOrDefault((month, category)))))
            .ToList();
    }

    /// <summary>
    /// This month's biggest spends by item name, highest first. Each item's price change compares
    /// its average unit price this month and last at the merchant where it was bought most often.
    /// </summary>
    /// <param name="purchases">Purchased lines from <paramref name="month"/> and the month before.</param>
    public static IReadOnlyList<TopItem> TopItems(IEnumerable<ItemPurchase> purchases, Month month, int limit)
    {
        var all = purchases.ToList();
        var lastMonth = all.Where(p => month.Previous.Contains(p.Date)).ToLookup(p => ItemKey(p.Name));

        return all
            .Where(p => month.Contains(p.Date))
            .GroupBy(p => ItemKey(p.Name))
            .Select(item => new TopItem(
                Name: MostCommon(item.Select(p => p.Name.Trim())),
                Category: MostCommon(item.Select(p => p.Category)),
                Total: item.Sum(p => p.Amount),
                ReceiptCount: item.Select(p => p.ReceiptId).Distinct().Count(),
                PriceChange: PriceChangeFor(item.ToList(), lastMonth[item.Key].ToList())))
            .OrderByDescending(i => i.Total)
            .ThenBy(i => i.Name, StringComparer.OrdinalIgnoreCase)
            .Take(limit)
            .ToList();
    }

    private static PriceChange? PriceChangeFor(List<ItemPurchase> thisMonth, List<ItemPurchase> lastMonth)
    {
        var before = lastMonth
            .GroupBy(p => p.Merchant)
            .ToDictionary(g => g.Key, g => g.Average(UnitPrice));

        var comparisons = thisMonth
            .GroupBy(p => p.Merchant)
            .Where(g => before.GetValueOrDefault(g.Key) > 0)
            .Select(g => (
                Merchant: g.Key,
                Purchases: g.Count(),
                Ratio: (double)(g.Average(UnitPrice) / before[g.Key]) - 1))
            .OrderByDescending(c => c.Purchases)
            .ThenByDescending(c => Math.Abs(c.Ratio))
            .ToList();

        if (comparisons.Count == 0)
        {
            return null;
        }

        var (merchant, _, ratio) = comparisons[0];
        ratio = Math.Round(ratio, 4);
        return ratio == 0 ? null : new PriceChange(ratio, merchant);
    }

    private static decimal UnitPrice(ItemPurchase p) =>
        p.UnitPrice ?? (p.Quantity > 0 ? p.Amount / p.Quantity : p.Amount);

    private static string ItemKey(string name) => name.Trim().ToUpperInvariant();

    /// <summary>The most frequent value; ties go to the one seen first.</summary>
    private static T MostCommon<T>(IEnumerable<T> values) =>
        values.GroupBy(v => v).OrderByDescending(g => g.Count()).First().Key;

    private static long SumTotals(IEnumerable<ReceiptSpend> receipts) => receipts.Sum(r => r.Total ?? 0);
}
