namespace Itemize.Core.Domain;

public enum ReceiptStatus
{
    /// <summary>Created; waiting for the app to upload the photo.</summary>
    PendingUpload,

    /// <summary>Photo uploaded; waiting for the extraction job.</summary>
    Queued,

    /// <summary>The AI is reading the receipt.</summary>
    Processing,

    /// <summary>Extracted and the totals add up.</summary>
    Processed,

    /// <summary>Extracted, but something needs a human to check (see ReviewIssues).</summary>
    NeedsReview,

    /// <summary>Extraction failed after retries (see FailureReason).</summary>
    Failed,
}
