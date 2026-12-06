namespace Itemize.Core.Domain;

/// <summary>How a split shares service charge, tax, and discounts nobody was assigned.</summary>
public enum ExtrasMode
{
    /// <summary>In proportion to what each person ordered.</summary>
    Proportional,

    /// <summary>Evenly between everyone.</summary>
    Equal,
}
