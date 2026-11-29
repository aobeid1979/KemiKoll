using KemiKoll.Application.Products;

namespace KemiKoll.Application.Exports;

/// <summary>Everything an export file shows: the products and the lines above the table.</summary>
/// <param name="Products">The products, in the order they should appear.</param>
/// <param name="ExportDate">The date printed in the file.</param>
/// <param name="Selection">
/// Which filter was used, for example "Needs attention · Search: aspen",
/// or <see langword="null"/> when every product is included.
/// </param>
/// <param name="Columns">
/// The columns, in file order (see <see cref="InventoryColumns.Normalize"/>).
/// <see langword="null"/> means <see cref="InventoryColumns.Default"/>.
/// </param>
public sealed record InventorySheet(
    IReadOnlyList<ProductSummary> Products,
    DateOnly ExportDate,
    string? Selection = null,
    IReadOnlyList<InventoryColumn>? Columns = null)
{
    /// <summary>The columns to write: <see cref="Columns"/>, or the default columns.</summary>
    public IReadOnlyList<InventoryColumn> ColumnsToWrite => Columns ?? InventoryColumns.Default;
}
