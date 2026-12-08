using Itemize.Core.Common;
using Itemize.Core.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Itemize.Core.Data;

/// <summary>
/// Development-only sample data: a demo account with 13 months of receipts from Philippine merchants,
/// so the dashboard has something to show before scanning exists. Running it again replaces the demo
/// account's receipts with fresh ones dated around today.
/// Run: <c>dotnet run --project src/Itemize.Api -- --seed-demo</c>
/// </summary>
/// <remarks>
/// Uses only the groceries, dining, and transport categories, the ones the web app draws so far.
/// Prices drift from month to month so "Top Items" has price changes to show, and two of this
/// month's receipts need review.
/// </remarks>
public static class DemoData
{
    public const string Email = "demo@example.com";
    public const string Password = "Demo1234!";

    /// <returns>How many receipts were created.</returns>
    public static async Task<int> SeedAsync(
        ItemizeDbContext db, UserManager<AppUser> users, TimeProvider clock, CancellationToken ct = default)
    {
        var user = await users.FindByEmailAsync(Email);
        if (user is null)
        {
            user = new AppUser
            {
                UserName = Email,
                Email = Email,
                EmailConfirmed = true,
                DisplayName = "Jamie Cruz",
                MonthlyBudget = 2_000_000, // ₱20,000
            };
            var created = await users.CreateAsync(user, Password);
            if (!created.Succeeded)
            {
                throw new InvalidOperationException(
                    "Couldn't create the demo user: " + string.Join(" ", created.Errors.Select(e => e.Description)));
            }
        }
        else
        {
            // Line items go with them (ON DELETE CASCADE).
            await db.Receipts.Where(r => r.UserId == user.Id).ExecuteDeleteAsync(ct);
        }

        var receipts = new Generator(user.Id, clock).Generate();
        db.Receipts.AddRange(receipts);
        await db.SaveChangesAsync(ct);
        return receipts.Count;
    }

    private enum Unit { Each, Kilo, Liter, Fare }

    private sealed record Product(string PrintedText, string Name, long Price, Unit Unit = Unit.Each);

    private sealed record Store(
        string Name, Category Category, string City, int VisitsPerMonth, int MinItems, int MaxItems, Product[] Products);

    private static readonly Product[] Supermarket =
    [
        new("DINORADO RICE 5KG", "Rice 5kg", 34500),
        new("MAGNOLIA FRESH MILK 1L", "Fresh milk", 11250),
        new("EGGS LARGE 12S", "Eggs (12)", 11800),
        new("CHICKEN BREAST", "Chicken breast", 26000, Unit.Kilo),
        new("PORK LIEMPO", "Pork liempo", 38500, Unit.Kilo),
        new("LAKATAN", "Bananas", 9500, Unit.Kilo),
        new("NESCAFE 3IN1 ORIG 30S", "Instant coffee", 23900),
        new("BAGUIO VEG OIL 1L", "Cooking oil", 13500),
        new("CENTURY TUNA FLKS 155G", "Canned tuna", 4650),
        new("DATU PUTI SOY SAUCE 1L", "Soy sauce", 6850),
        new("GARDENIA CLASSIC 600G", "Bread", 8900),
        new("ARIEL POWDER 1KG", "Laundry detergent", 19500),
    ];

    private static readonly Store[] Stores =
    [
        new("SM Supermarket", Category.Groceries, "Quezon City", 2, 6, 10, Supermarket),
        new("Puregold", Category.Groceries, "Pasig City", 2, 5, 9,
            [.. Supermarket.Select(p => p with { Price = RoundToQuarter(p.Price * 0.97m) })]),
        new("Alfamart", Category.Groceries, "Makati City", 3, 1, 4,
        [
            new("WILKINS DISTILLED 1L", "Bottled water", 2500),
            new("PIATTOS CHEESE 85G", "Chips", 3850),
            new("C2 APPLE 500ML", "Iced tea", 2900),
            new("GARDENIA CLASSIC 600G", "Bread", 9100),
            new("LUCKY ME PANCIT CANTON", "Instant noodles", 1650),
            new("MAGNOLIA FRESH MILK 1L", "Fresh milk", 11500),
        ]),
        new("Jollibee", Category.Dining, "Quezon City", 3, 2, 4,
        [
            new("1PC CHICKENJOY W/ RICE", "Chickenjoy", 9900),
            new("JOLLY SPAGHETTI", "Spaghetti", 7000),
            new("YUMBURGER", "Burger", 4500),
            new("1PC BURGER STEAK", "Burger steak", 7500),
            new("COKE MEDIUM", "Soft drink", 5500),
            new("PEACH MANGO PIE", "Peach mango pie", 4300),
        ]),
        new("Mang Inasal", Category.Dining, "Pasig City", 2, 2, 3,
        [
            new("PM1 PAA LARGE", "Chicken inasal", 17900),
            new("EXTRA RICE", "Rice", 2500),
            new("HALO-HALO", "Halo-halo", 7500),
            new("PEPSI REGULAR", "Soft drink", 4500),
        ]),
        new("Bo's Coffee", Category.Dining, "Makati City", 3, 1, 2,
        [
            new("CAFE LATTE 12OZ", "Coffee", 16500),
            new("AMERICANO 12OZ", "Coffee", 13500),
            new("ENSAYMADA", "Ensaymada", 8500),
            new("BANANA BREAD", "Banana bread", 9500),
        ]),
        new("Chowking", Category.Dining, "Taguig City", 2, 2, 3,
        [
            new("CHAO FAN W/ SIOMAI", "Chao fan", 11900),
            new("PORK ASADO SIOPAO", "Siopao", 5500),
            new("HALO-HALO REGULAR", "Halo-halo", 8900),
            new("ICED TEA REGULAR", "Iced tea", 4500),
        ]),
        new("Petron", Category.Transport, "Quezon City", 2, 1, 1, [new("XCS 91", "Fuel", 6450, Unit.Liter)]),
        new("Shell", Category.Transport, "Makati City", 1, 1, 1, [new("FUELSAVE GASOLINE 91", "Fuel", 6550, Unit.Liter)]),
        new("Grab", Category.Transport, "Metro Manila", 3, 1, 1, [new("GRABCAR RIDE FARE", "Grab ride", 25000, Unit.Fare)]),
        new("LRT-2", Category.Transport, "Manila", 1, 1, 1, [new("BEEP STORED VALUE LOAD", "Beep card load", 50000)]),
    ];

    private sealed class Generator(Guid userId, TimeProvider clock)
    {
        private readonly Random _random = new(42);
        private readonly DateOnly _today = PhilippineTime.Today(clock);
        private readonly Dictionary<string, int> _invoiceNumbers = [];

        public List<Receipt> Generate()
        {
            var thisMonth = Month.Of(_today);
            var receipts = new List<Receipt>();

            for (var monthsAgo = 12; monthsAgo >= 0; monthsAgo--)
            {
                var month = Month.Of(thisMonth.Start.AddMonths(-monthsAgo));
                var lastDay = monthsAgo == 0 ? _today : month.End.AddDays(-1);
                var shareOfMonth = (double)lastDay.Day / month.End.AddDays(-1).Day;

                foreach (var store in Stores)
                {
                    var visits = Math.Max(0, store.VisitsPerMonth + _random.Next(-1, 2));
                    visits = (int)Math.Ceiling(visits * shareOfMonth);
                    for (var v = 0; v < visits; v++)
                    {
                        var day = month.Start.AddDays(_random.Next(lastDay.Day));
                        receipts.Add(CreateReceipt(store, day, monthsAgo));
                    }
                }
            }

            FlagForReview(receipts.Where(r => thisMonth.Contains(r.PurchaseDate!.Value)).ToList());
            return receipts;
        }

        private Receipt CreateReceipt(Store store, DateOnly date, int monthsAgo)
        {
            var count = _random.Next(store.MinItems, store.MaxItems + 1);
            var products = store.Products.OrderBy(_ => _random.Next()).Take(count).ToList();

            var lines = products.Select((product, i) =>
            {
                var price = product.Unit == Unit.Fare
                    ? _random.Next(150, 421) * 100L // each ride costs ₱150–₱420
                    : PriceFor(product, monthsAgo);
                var quantity = QuantityFor(product);
                return new ReceiptLineItem
                {
                    Position = i + 1,
                    Kind = LineItemKind.Item,
                    PrintedText = product.PrintedText,
                    Name = product.Name,
                    Category = store.Category,
                    Quantity = quantity,
                    UnitPrice = price,
                    Amount = (long)Math.Round(price * quantity, MidpointRounding.AwayFromZero),
                };
            }).ToList();

            var total = lines.Sum(l => l.Amount);
            var vatable = (long)Math.Round(total / 1.12m, MidpointRounding.AwayFromZero);
            var time = new TimeOnly(_random.Next(7, 22), _random.Next(60));
            var scannedAt = new DateTimeOffset(date.ToDateTime(time), PhilippineTime.Offset)
                .AddMinutes(_random.Next(5, 120))
                .ToUniversalTime();
            if (scannedAt > clock.GetUtcNow())
            {
                scannedAt = clock.GetUtcNow();
            }

            return new Receipt
            {
                UserId = userId,
                Status = ReceiptStatus.Processed,
                ImageKey = $"demo/{Guid.CreateVersion7()}.jpg",
                MerchantName = store.Name,
                MerchantAddress = store.City,
                MerchantTin = $"000-{Array.IndexOf(Stores, store) + 101:000}-000-000",
                InvoiceNumber = NextInvoiceNumber(store),
                PurchaseDate = date,
                PurchaseTime = time,
                Currency = "PHP",
                Category = store.Category,
                Subtotal = total,
                TaxInclusive = true,
                VatableSales = vatable,
                VatAmount = total - vatable,
                Total = total,
                ExtractionModel = "demo-seed",
                CreatedAt = scannedAt,
                UpdatedAt = scannedAt,
                LineItems = lines,
            };
        }

        /// <summary>Today's price, drifting a little each month (fuel also wobbles).</summary>
        private static long PriceFor(Product product, int monthsAgo)
        {
            // A stable per-product drift between -1% and +2% a month (string.GetHashCode changes per run).
            var seed = product.PrintedText.Sum(c => c);
            var monthlyDrift = (seed % 4 - 1) * 0.0075m;
            var factor = 1 - monthlyDrift * monthsAgo;
            if (product.Unit == Unit.Liter)
            {
                factor += (decimal)Math.Sin(monthsAgo * 1.7 + seed) * 0.03m;
            }

            return RoundToQuarter(product.Price * factor);
        }

        private decimal QuantityFor(Product product) => product.Unit switch
        {
            Unit.Kilo => Math.Round(0.4m + (decimal)_random.NextDouble() * 1.1m, 3),
            Unit.Liter => Math.Round(15m + (decimal)_random.NextDouble() * 20m, 3),
            Unit.Fare => 1,
            _ => _random.Next(10) switch { < 7 => 1, < 9 => 2, _ => 3 },
        };

        /// <summary>Two of this month's receipts need review, as the scanner would flag them.</summary>
        private static void FlagForReview(List<Receipt> thisMonth)
        {
            var newestFirst = thisMonth.OrderByDescending(r => r.PurchaseDate).ThenByDescending(r => r.CreatedAt).ToList();

            if (newestFirst.FirstOrDefault(r => r.Category == Category.Dining) is { } mismatch)
            {
                mismatch.Status = ReceiptStatus.NeedsReview;
                mismatch.ReviewIssues = [ReviewIssue.TotalMismatch];
                mismatch.Total += 500; // printed total reads ₱5 more than the items add up to
            }

            if (newestFirst.FirstOrDefault(r => r.Category == Category.Groceries && r.Status == ReceiptStatus.Processed)
                is { } blurry)
            {
                blurry.Status = ReceiptStatus.NeedsReview;
                blurry.ReviewIssues = [ReviewIssue.DateUnreadable, ReviewIssue.ItemsUnreadable];
                blurry.PurchaseTime = null; // date falls back to the scan date
            }
        }

        private string NextInvoiceNumber(Store store)
        {
            var next = _invoiceNumbers.GetValueOrDefault(store.Name, 1000) + 1;
            _invoiceNumbers[store.Name] = next;
            return $"SI-{next:000000}";
        }
    }

    private static long RoundToQuarter(decimal centavos) =>
        (long)(Math.Round(centavos / 25m, MidpointRounding.AwayFromZero) * 25);
}
