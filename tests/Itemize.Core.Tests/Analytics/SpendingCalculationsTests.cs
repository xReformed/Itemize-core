using Itemize.Core.Analytics;
using Itemize.Core.Common;
using Itemize.Core.Domain;

namespace Itemize.Core.Tests.Analytics;

public class SpendingCalculationsTests
{
    private static readonly Month December = Month.Of(2026, 12);

    private static ReceiptSpend Spend(string date, string merchant, long? total, Category category = Category.Dining) =>
        new(DateOnly.Parse(date), merchant, category, total);

    [Fact]
    public void Summarize_totals_this_month_and_last_and_finds_the_extremes()
    {
        var receipts = new[]
        {
            Spend("2026-11-20", "Petron", 150000),
            Spend("2026-12-01", "Jollibee", 25000),
            Spend("2026-12-03", "SM Supermarket", 320000),
            Spend("2026-12-05", "Bo's Coffee", 16500),
        };

        var summary = SpendingCalculations.Summarize(receipts, December, needsReviewCount: 2);

        Assert.Equal(361500, summary.MonthTotal);
        Assert.Equal(150000, summary.PreviousMonthTotal);
        Assert.Equal(3, summary.ReceiptCount);
        Assert.Equal(new MerchantTotal("SM Supermarket", 320000), summary.Highest);
        Assert.Equal(new MerchantTotal("Bo's Coffee", 16500), summary.Lowest);
        Assert.Equal(2, summary.NeedsReviewCount);
    }

    [Fact]
    public void Summarize_skips_unreadable_totals_for_highest_and_lowest_but_still_counts_the_receipt()
    {
        var receipts = new[] { Spend("2026-12-01", "Jollibee", 25000), Spend("2026-12-02", "Blurry", null) };

        var summary = SpendingCalculations.Summarize(receipts, December, 0);

        Assert.Equal(2, summary.ReceiptCount);
        Assert.Equal(25000, summary.MonthTotal);
        Assert.Equal("Jollibee", summary.Lowest!.Merchant);
    }

    [Fact]
    public void Summarize_has_no_extremes_for_an_empty_month()
    {
        var summary = SpendingCalculations.Summarize([Spend("2026-11-05", "Petron", 150000)], December, 0);

        Assert.Equal(0, summary.MonthTotal);
        Assert.Null(summary.Highest);
        Assert.Null(summary.Lowest);
    }

    [Fact]
    public void SpendingByMonth_returns_every_month_with_every_category()
    {
        var receipts = new[]
        {
            Spend("2026-03-10", "SM Supermarket", 100000, Category.Groceries),
            Spend("2026-03-15", "Puregold", 50000, Category.Groceries),
            Spend("2026-03-20", "Grab", 30000, Category.Transport),
            Spend("2025-03-20", "Last year", 99999, Category.Groceries),
        };

        var history = SpendingCalculations.SpendingByMonth(receipts, 2026);

        Assert.Equal(12, history.Count);
        Assert.Equal("2026-01", history[0].Month);
        Assert.Equal("2026-12", history[11].Month);
        Assert.All(history, m => Assert.Equal(Enum.GetValues<Category>().Length, m.ByCategory.Count));

        var march = history[2].ByCategory;
        Assert.Equal(150000, march["groceries"]);
        Assert.Equal(30000, march["transport"]);
        Assert.Equal(0, march["dining"]);
        Assert.Equal(0, history[0].ByCategory["groceries"]);
    }

    private static ItemPurchase Purchase(
        string date, string merchant, string name, long amount, long? unitPrice = null, decimal quantity = 1,
        Guid? receiptId = null) =>
        new(receiptId ?? Guid.NewGuid(), DateOnly.Parse(date), merchant, name, Category.Dining, quantity, unitPrice, amount);

    [Fact]
    public void TopItems_groups_by_name_ignoring_case_and_orders_by_spend()
    {
        var sameReceipt = Guid.NewGuid();
        var purchases = new[]
        {
            Purchase("2026-12-01", "Bo's Coffee", "Coffee", 16500, receiptId: sameReceipt),
            Purchase("2026-12-01", "Bo's Coffee", "coffee ", 13500, receiptId: sameReceipt),
            Purchase("2026-12-02", "Bo's Coffee", "Coffee", 16500),
            Purchase("2026-12-02", "Jollibee", "Chickenjoy", 9900),
            Purchase("2026-12-03", "Jollibee", "Spaghetti", 7000),
            Purchase("2026-11-30", "Jollibee", "Spaghetti", 99999), // last month: not this month's spend
        };

        var items = SpendingCalculations.TopItems(purchases, December, limit: 2);

        Assert.Equal(2, items.Count);
        Assert.Equal("Coffee", items[0].Name);
        Assert.Equal(46500, items[0].Total);
        Assert.Equal(2, items[0].ReceiptCount); // two lines on one receipt + one more receipt
        Assert.Equal("Chickenjoy", items[1].Name);
    }

    [Fact]
    public void TopItems_reports_the_unit_price_change_at_the_merchant_bought_from_most()
    {
        var purchases = new[]
        {
            // Milk: ₱100 → ₱112 at SM (bought twice this month), ₱100 → ₱90 at Puregold (once).
            Purchase("2026-11-10", "SM Supermarket", "Milk", 10000, unitPrice: 10000),
            Purchase("2026-11-10", "Puregold", "Milk", 10000, unitPrice: 10000),
            Purchase("2026-12-02", "SM Supermarket", "Milk", 11200, unitPrice: 11200),
            Purchase("2026-12-09", "SM Supermarket", "Milk", 22400, unitPrice: 11200, quantity: 2),
            Purchase("2026-12-05", "Puregold", "Milk", 9000, unitPrice: 9000),
        };

        var milk = Assert.Single(SpendingCalculations.TopItems(purchases, December, 5));

        Assert.Equal(new PriceChange(0.12, "SM Supermarket"), milk.PriceChange);
    }

    [Fact]
    public void TopItems_works_out_unit_price_from_amount_and_quantity_when_not_printed()
    {
        var purchases = new[]
        {
            Purchase("2026-11-10", "Petron", "Fuel", 130000, quantity: 20m), // ₱65.00/L
            Purchase("2026-12-10", "Petron", "Fuel", 133900, quantity: 20m), // ₱66.95/L
        };

        var fuel = Assert.Single(SpendingCalculations.TopItems(purchases, December, 5));

        Assert.Equal(new PriceChange(0.03, "Petron"), fuel.PriceChange);
    }

    [Fact]
    public void TopItems_has_no_price_change_without_last_month_or_when_the_price_held()
    {
        var purchases = new[]
        {
            Purchase("2026-12-01", "Jollibee", "Chickenjoy", 9900, unitPrice: 9900),
            Purchase("2026-11-01", "Jollibee", "Spaghetti", 7000, unitPrice: 7000),
            Purchase("2026-12-01", "Jollibee", "Spaghetti", 7000, unitPrice: 7000),
            Purchase("2026-11-01", "Mang Inasal", "Halo-halo", 7500, unitPrice: 7500),
            Purchase("2026-12-01", "Chowking", "Halo-halo", 8900, unitPrice: 8900), // different merchant
        };

        var items = SpendingCalculations.TopItems(purchases, December, 5);

        Assert.All(items, i => Assert.Null(i.PriceChange));
    }
}
