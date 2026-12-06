using Microsoft.AspNetCore.Identity;

namespace Itemize.Core.Domain;

/// <summary>
/// An Itemize account. Login fields (email, password hash, lockout, ...) come from <see cref="IdentityUser{TKey}"/>.
/// </summary>
public class AppUser : IdentityUser<Guid>
{
    public string? DisplayName { get; set; }

    /// <summary>ISO 4217 code used for new receipts, e.g. "PHP".</summary>
    public string DefaultCurrency { get; set; } = "PHP";

    /// <summary>Monthly spending budget in cents; null until the user sets one.</summary>
    public long? MonthlyBudget { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
