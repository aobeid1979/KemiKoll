using Microsoft.AspNetCore.Mvc;

using SDBkoll.Application.Exports;
using SDBkoll.Application.Products;

namespace SDBkoll.Web.Exports;

/// <summary>
/// The options of the export page, as they arrive in the download address,
/// for example <c>/products/export.pdf?filter=NeedsAttention&amp;addedFrom=2026-11-01&amp;sort=Supplier</c>.
/// </summary>
/// <remarks>
/// The export page is a normal HTML form (method GET), so every field is a query parameter.
/// Empty date fields arrive as empty text and become <see langword="null"/> (no limit).
/// </remarks>
/// <param name="Q">Search text.</param>
/// <param name="Filter">Quick filter.</param>
/// <param name="RevisionFrom">Earliest data sheet revision date.</param>
/// <param name="RevisionTo">Latest data sheet revision date.</param>
/// <param name="AddedFrom">Earliest date added.</param>
/// <param name="AddedTo">Latest date added.</param>
/// <param name="ChangedFrom">Earliest date last edited.</param>
/// <param name="ChangedTo">Latest date last edited.</param>
/// <param name="Sort">Order of the rows.</param>
/// <param name="Location">Only products at this location; missing for every location.</param>
/// <param name="Columns">
/// The ticked columns, for example <c>columns=Product&amp;columns=Supplier</c>.
/// Missing (an old link without columns) means the default columns.
/// </param>
internal sealed record ExportQuery(
    [FromQuery(Name = "q")] string? Q,
    [FromQuery(Name = "filter")] ProductFilter? Filter,
    [FromQuery(Name = "revisionFrom")] DateOnly? RevisionFrom,
    [FromQuery(Name = "revisionTo")] DateOnly? RevisionTo,
    [FromQuery(Name = "addedFrom")] DateOnly? AddedFrom,
    [FromQuery(Name = "addedTo")] DateOnly? AddedTo,
    [FromQuery(Name = "changedFrom")] DateOnly? ChangedFrom,
    [FromQuery(Name = "changedTo")] DateOnly? ChangedTo,
    [FromQuery(Name = "sort")] InventorySort? Sort,
    [FromQuery(Name = "columns")] string[]? Columns,
    [FromQuery(Name = "location")] string? Location)
{
    /// <summary>The options as the Application layer's selection.</summary>
    /// <returns>The selection to export.</returns>
    public InventorySelection ToSelection() => new(
        Q,
        Filter ?? ProductFilter.All,
        RevisionFrom,
        RevisionTo,
        AddedFrom,
        AddedTo,
        ChangedFrom,
        ChangedTo,
        Sort ?? InventorySort.Name,
        Location);

    /// <summary>The ticked columns; unknown names are ignored. <see langword="null"/> = default columns.</summary>
    /// <returns>The columns, or <see langword="null"/>.</returns>
    public IEnumerable<InventoryColumn>? ToColumns() =>
        Columns is null || Columns.Length == 0
            ? null
            : Columns
                .Select(name => Enum.TryParse<InventoryColumn>(name, ignoreCase: true, out var column) ? column : (InventoryColumn?)null)
                .OfType<InventoryColumn>()
                .ToList();
}
