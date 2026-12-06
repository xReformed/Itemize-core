namespace Itemize.Core.Domain;

/// <summary>
/// A bill split for one receipt. What each person owes isn't stored: it is calculated
/// from the line items and their shares, so it stays correct after edits.
/// </summary>
public class Split
{
    public Guid Id { get; set; }

    public Guid ReceiptId { get; set; }
    public Receipt Receipt { get; set; } = null!;

    /// <summary>Defaults to the merchant name.</summary>
    public required string Title { get; set; }

    public ExtrasMode ExtrasMode { get; set; } = ExtrasMode.Proportional;

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public List<SplitParticipant> Participants { get; set; } = [];
}
