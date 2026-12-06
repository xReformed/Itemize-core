namespace Itemize.Core.Domain;

/// <summary>One printed line on a receipt: an item, or a discount such as "LESS 20% SC".</summary>
public class ReceiptLineItem
{
    public Guid Id { get; set; }

    public Guid ReceiptId { get; set; }
    public Receipt Receipt { get; set; } = null!;

    /// <summary>Order on the printed receipt, starting at 1.</summary>
    public int Position { get; set; }

    public LineItemKind Kind { get; set; } = LineItemKind.Item;

    /// <summary>Text exactly as printed, e.g. "NESCAFE 3IN1 30S".</summary>
    public required string PrintedText { get; set; }

    /// <summary>Clean name from the AI, e.g. "Coffee". The "top items" analytics group by it.</summary>
    public string? Name { get; set; }

    public Category? Category { get; set; }

    /// <summary>A count, or a weight for weighed items (0.452 kg).</summary>
    public decimal Quantity { get; set; } = 1;

    /// <summary>Price per unit in cents, when printed.</summary>
    public long? UnitPrice { get; set; }

    /// <summary>Line total in cents, as printed. Negative for discounts and voids.</summary>
    public long Amount { get; set; }

    /// <summary>Who had this line, when the receipt has a split.</summary>
    public List<SplitItemShare> Shares { get; set; } = [];
}
