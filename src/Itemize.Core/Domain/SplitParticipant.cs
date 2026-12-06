namespace Itemize.Core.Domain;

/// <summary>A person at the table. Just a name: friends don't need an Itemize account.</summary>
public class SplitParticipant
{
    public Guid Id { get; set; }

    public Guid SplitId { get; set; }
    public Split Split { get; set; } = null!;

    public required string DisplayName { get; set; }

    /// <summary>The person who paid the bill; everyone else owes them. At most one per split.</summary>
    public bool IsPayer { get; set; }

    /// <summary>When this person paid the payer back.</summary>
    public DateTimeOffset? SettledAt { get; set; }

    public List<SplitItemShare> Shares { get; set; } = [];
}
