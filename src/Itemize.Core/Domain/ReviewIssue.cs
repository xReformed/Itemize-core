namespace Itemize.Core.Domain;

/// <summary>Why a receipt was flagged for review. Matches the web app's ReviewIssue type.</summary>
public enum ReviewIssue
{
    TotalMismatch,
    DateUnreadable,
    MerchantUnclear,
    ItemsUnreadable,
}
