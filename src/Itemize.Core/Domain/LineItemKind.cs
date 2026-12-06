namespace Itemize.Core.Domain;

public enum LineItemKind
{
    /// <summary>Something bought.</summary>
    Item,

    /// <summary>A printed deduction, e.g. "LESS 20% SC" or "LESS VAT". Negative amount.</summary>
    Discount,
}
