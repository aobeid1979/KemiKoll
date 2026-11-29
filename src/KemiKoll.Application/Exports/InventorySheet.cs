using System.Globalization;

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

    /// <summary>
    /// The line under the title, the same in every format:
    /// "Exported 2026-11-29 · 3 products · Hazardous · Added from 2026-11-01".
    /// </summary>
    /// <returns>The line.</returns>
    public string Subtitle()
    {
        var exported = ExportDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var count = Products.Count == 1 ? "1 product" : $"{Products.Count} products";
        return Selection is null
            ? $"Exported {exported} · {count}"
            : $"Exported {exported} · {count} · {Selection}";
    }
}
