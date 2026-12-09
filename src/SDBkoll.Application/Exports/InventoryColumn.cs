using SDBkoll.Application.Products;

namespace SDBkoll.Application.Exports;

/// <summary>A column the user can include in an export file.</summary>
/// <remarks>The order of the values is the order of the columns in the file.</remarks>
public enum InventoryColumn
{
    /// <summary>Product name. Always included.</summary>
    Product,

    /// <summary>Supplier.</summary>
    Supplier,

    /// <summary>Where the product is kept, for example "Paint room".</summary>
    Location,

    /// <summary>Hazard statement codes, for example "H225, H319".</summary>
    HazardStatements,

    /// <summary>Pictogram codes, for example "GHS02, GHS07".</summary>
    Pictograms,

    /// <summary>"Yes" or "No".</summary>
    Hazardous,

    /// <summary>Data sheet status: Up to date, Due for review, Missing, Not required.</summary>
    DataSheet,

    /// <summary>Revision date of the latest data sheet.</summary>
    RevisionDate,

    /// <summary>Date the product was added.</summary>
    Added,

    /// <summary>Date the product was last edited.</summary>
    LastEdited,
}

/// <summary>
/// Which columns an export has, and the words used for them. Shared by all export formats
/// (Excel now, PDF later), so the files look the same.
/// </summary>
public static class InventoryColumns
{
    /// <summary>The columns of an export when the user has not chosen (the first Excel export had these).</summary>
    public static IReadOnlyList<InventoryColumn> Default { get; } =
    [
        InventoryColumn.Product,
        InventoryColumn.Supplier,
        InventoryColumn.HazardStatements,
        InventoryColumn.Pictograms,
        InventoryColumn.Hazardous,
        InventoryColumn.DataSheet,
        InventoryColumn.RevisionDate,
    ];

    /// <summary>Every column, in file order.</summary>
    public static IReadOnlyList<InventoryColumn> All { get; } = Enum.GetValues<InventoryColumn>();

    /// <summary>
    /// Cleans up the user's choice: <see cref="InventoryColumn.Product"/> is always included,
    /// duplicates and unknown values are removed, and the columns are put in file order.
    /// </summary>
    /// <param name="columns">The chosen columns, or <see langword="null"/> for <see cref="Default"/>.</param>
    /// <returns>The columns to write.</returns>
    public static IReadOnlyList<InventoryColumn> Normalize(IEnumerable<InventoryColumn>? columns)
    {
        if (columns is null)
        {
            return Default;
        }

        return columns
            .Append(InventoryColumn.Product)
            .Where(Enum.IsDefined)
            .Distinct()
            .Order()
            .ToList();
    }

    /// <summary>The column heading, for example "Hazard statements".</summary>
    /// <param name="column">The column.</param>
    /// <returns>The heading.</returns>
    public static string Header(InventoryColumn column) => column switch
    {
        InventoryColumn.Product => "Product",
        InventoryColumn.Supplier => "Supplier",
        InventoryColumn.Location => "Location",
        InventoryColumn.HazardStatements => "Hazard statements",
        InventoryColumn.Pictograms => "Pictograms",
        InventoryColumn.Hazardous => "Hazardous",
        InventoryColumn.DataSheet => "Data sheet",
        InventoryColumn.RevisionDate => "Revision date",
        InventoryColumn.Added => "Added",
        InventoryColumn.LastEdited => "Last edited",
        _ => throw new ArgumentOutOfRangeException(nameof(column), column, "Unknown column."),
    };

    /// <summary>
    /// The date in a date column, or <see langword="null"/> for a text column or a missing date.
    /// Formats write dates as real dates, so they can be sorted in Excel.
    /// </summary>
    /// <param name="product">The product.</param>
    /// <param name="column">The column.</param>
    /// <returns>The date, or <see langword="null"/>.</returns>
    public static DateOnly? Date(ProductSummary product, InventoryColumn column)
    {
        ArgumentNullException.ThrowIfNull(product);
        return column switch
        {
            InventoryColumn.RevisionDate => product.DataSheetRevisionDate,
            InventoryColumn.Added => product.AddedOn,
            InventoryColumn.LastEdited => product.LastChangedOn,
            _ => null,
        };
    }

    /// <summary><see langword="true"/> for the columns that hold dates.</summary>
    /// <param name="column">The column.</param>
    /// <returns>Whether the column holds dates.</returns>
    public static bool IsDate(InventoryColumn column) =>
        column is InventoryColumn.RevisionDate or InventoryColumn.Added or InventoryColumn.LastEdited;

    /// <summary>The text in a text column, for example "H225, H319" or "Due for review".</summary>
    /// <param name="product">The product.</param>
    /// <param name="column">The column. For date columns this returns an empty string; use <see cref="Date"/>.</param>
    /// <returns>The text.</returns>
    public static string Text(ProductSummary product, InventoryColumn column)
    {
        ArgumentNullException.ThrowIfNull(product);
        return column switch
        {
            InventoryColumn.Product => product.Name,
            InventoryColumn.Supplier => product.Supplier,
            InventoryColumn.Location => product.Location ?? string.Empty,
            InventoryColumn.HazardStatements => string.Join(", ", product.HazardCodes),
            InventoryColumn.Pictograms => string.Join(", ", product.PictogramCodes),
            InventoryColumn.Hazardous => product.IsHazardous ? "Yes" : "No",
            InventoryColumn.DataSheet => StatusText(product.DataSheetStatus),
            _ => string.Empty,
        };
    }

    // The same words as on the product list page.
    private static string StatusText(DataSheetStatus status) => status switch
    {
        DataSheetStatus.UpToDate => "Up to date",
        DataSheetStatus.DueForReview => "Due for review",
        DataSheetStatus.Missing => "Missing",
        _ => "Not required",
    };
}
