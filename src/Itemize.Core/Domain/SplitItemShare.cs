namespace Itemize.Core.Domain;

/// <summary>
/// Records that a participant had (part of) a line item. <see cref="Shares"/> is a weight:
/// two people with 1 each pay half; with 2 and 1, the first pays two thirds.
/// The line item must belong to the split's receipt (checked in code, not by the database).
/// </summary>
public class SplitItemShare
{
    public Guid LineItemId { get; set; }
    public ReceiptLineItem LineItem { get; set; } = null!;

    public Guid ParticipantId { get; set; }
    public SplitParticipant Participant { get; set; } = null!;

    public int Shares { get; set; } = 1;
}
