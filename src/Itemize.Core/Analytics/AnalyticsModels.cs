using Itemize.Core.Domain;

namespace Itemize.Core.Analytics;

// Response shapes: each matches the web app's type of the same name (src/types/analytics.ts).
// Money is in centavos.

/// <summary>The Total Monthly Spend card.</summary>
/// <param name="Highest">The month's largest receipt; absent when the month has none.</param>
/// <param name="Lowest">The month's smallest receipt; absent when the month has none.</param>
/// <param name="NeedsReviewCount">Receipts from any month still waiting for review.</param>
public sealed record SpendSummary(
    long MonthTotal,
    long PreviousMonthTotal,
    int ReceiptCount,
    MerchantTotal? Highest,
    MerchantTotal? Lowest,
    int NeedsReviewCount);

public sealed record MerchantTotal(string Merchant, long Total);

/// <summary>One month of the Spending History chart.</summary>
/// <param name="Month">"yyyy-MM".</param>
/// <param name="ByCategory">Spend per category ("groceries", "dining", ...); every category is present, 0 if unused.</param>
public sealed record MonthlySpending(string Month, IReadOnlyDictionary<string, long> ByCategory);

/// <summary>The Budget Left card.</summary>
/// <param name="Budget">The user's monthly budget; absent until they set one.</param>
/// <param name="Spent">This month's spending.</param>
/// <param name="ItemsItemized">Purchased lines on this month's receipts.</param>
public sealed record BudgetSummary(long? Budget, long Spent, int ItemsItemized);

/// <summary>Spending on one item (e.g. "Coffee") this month, summed across receipts.</summary>
/// <param name="PriceChange">Unit-price change vs last month at one merchant; absent when there's nothing to compare.</param>
public sealed record TopItem(string Name, Category Category, long Total, int ReceiptCount, PriceChange? PriceChange);

/// <param name="Ratio">+0.12 = 12% pricier than last month.</param>
public sealed record PriceChange(double Ratio, string Merchant);

// Inputs to SpendingCalculations, loaded from the database.

/// <summary>One extracted receipt's spending facts.</summary>
public sealed record ReceiptSpend(DateOnly Date, string Merchant, Category Category, long? Total);

/// <summary>One purchased line on an extracted receipt.</summary>
public sealed record ItemPurchase(
    Guid ReceiptId,
    DateOnly Date,
    string Merchant,
    string Name,
    Category Category,
    decimal Quantity,
    long? UnitPrice,
    long Amount);
