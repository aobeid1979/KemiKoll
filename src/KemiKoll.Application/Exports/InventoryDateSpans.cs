using KemiKoll.Application.Products;

namespace KemiKoll.Application.Exports;

/// <summary>The earliest and latest date in the data, for one kind of date.</summary>
/// <param name="First">The earliest date.</param>
/// <param name="Last">The latest date.</param>
public sealed record DateSpan(DateOnly First, DateOnly Last);

/// <summary>
/// Which dates the products really have, so the export page can tell the user what to
/// choose, for example "Your products: added 2026-11-23 – 2026-11-29".
/// </summary>
/// <remarks>Without this hint it is easy to pick a range that contains no product and get an empty file.</remarks>
/// <param name="Revision">Span of the data sheet revision dates, or <see langword="null"/> when no product has a data sheet.</param>
/// <param name="Added">Span of the dates products were added, or <see langword="null"/> when there are no products.</param>
/// <param name="Changed">Span of the dates products were last edited, or <see langword="null"/> when there are no products.</param>
public sealed record InventoryDateSpans(DateSpan? Revision, DateSpan? Added, DateSpan? Changed)
{
    /// <summary>Finds the earliest and latest dates of each kind.</summary>
    /// <param name="products">All products.</param>
    /// <returns>The spans.</returns>
    public static InventoryDateSpans From(IReadOnlyList<ProductSummary> products)
    {
        ArgumentNullException.ThrowIfNull(products);

        return new InventoryDateSpans(
            Span(products.Select(p => p.DataSheetRevisionDate).OfType<DateOnly>()),
            Span(products.Select(p => p.AddedOn)),
            Span(products.Select(p => p.LastChangedOn)));
    }

    private static DateSpan? Span(IEnumerable<DateOnly> dates)
    {
        var list = dates.ToList();
        return list.Count == 0 ? null : new DateSpan(list.Min(), list.Max());
    }
}
