namespace Itemize.Core.Domain;

/// <summary>
/// One scanned receipt. Every money field is in cents (₱12.34 = 1234).
/// The columns hold the current values, which user corrections overwrite;
/// <see cref="RawExtraction"/> keeps the AI's original output untouched.
/// </summary>
public class Receipt
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public AppUser User { get; set; } = null!;

    public ReceiptStatus Status { get; set; } = ReceiptStatus.PendingUpload;

    /// <summary>Why the receipt needs a human to check it. Empty unless the status is NeedsReview.</summary>
    public List<ReviewIssue> ReviewIssues { get; set; } = [];

    /// <summary>Object key of the photo in S3 storage.</summary>
    public required string ImageKey { get; set; }

    public string? MerchantName { get; set; }
    public string? MerchantAddress { get; set; }

    /// <summary>The merchant's BIR Taxpayer Identification Number, as printed.</summary>
    public string? MerchantTin { get; set; }

    /// <summary>Sales invoice or OR number. Together with <see cref="MerchantTin"/> it identifies a receipt, which catches duplicate scans.</summary>
    public string? InvoiceNumber { get; set; }

    /// <summary>Date printed on the receipt: local wall-clock time, so no timezone.</summary>
    public DateOnly? PurchaseDate { get; set; }

    /// <summary>Time printed on the receipt, if any.</summary>
    public TimeOnly? PurchaseTime { get; set; }

    /// <summary>ISO 4217 code, e.g. "PHP".</summary>
    public string Currency { get; set; } = "PHP";

    public Category? Category { get; set; }

    public long? Subtotal { get; set; }
    public long? ServiceCharge { get; set; }
    public long? VatAmount { get; set; }

    /// <summary>True when item prices already include VAT, which is normal in the Philippines.</summary>
    public bool TaxInclusive { get; set; } = true;

    public long? VatableSales { get; set; }
    public long? VatExemptSales { get; set; }
    public long? ZeroRatedSales { get; set; }
    public long? Total { get; set; }

    public string? Notes { get; set; }

    /// <summary>The AI's original JSON output. Never edited.</summary>
    public string? RawExtraction { get; set; }

    /// <summary>Model that read the receipt, e.g. "claude-opus-5-5".</summary>
    public string? ExtractionModel { get; set; }

    /// <summary>Version of the extraction prompt, e.g. "v1".</summary>
    public string? ExtractionPromptVersion { get; set; }

    /// <summary>Why extraction failed, when the status is Failed.</summary>
    public string? FailureReason { get; set; }

    /// <summary>When the user confirmed the receipt is correct.</summary>
    public DateTimeOffset? ReviewedAt { get; set; }

    /// <summary>When the user last corrected anything.</summary>
    public DateTimeOffset? UserEditedAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public List<ReceiptLineItem> LineItems { get; set; } = [];
    public Split? Split { get; set; }
}
