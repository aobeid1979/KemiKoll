using System.Globalization;

using SDBkoll.Application.Products;

namespace SDBkoll.Application.Exports;

/// <summary>How the exported products are sorted.</summary>
public enum InventorySort
{
    /// <summary>By product name, A–Z (as on the product list).</summary>
    Name,

    /// <summary>By supplier, A–Z, then by name.</summary>
    Supplier,

    /// <summary>By data sheet revision date, oldest first (the ones to check first); products without a sheet last.</summary>
    RevisionDate,

    /// <summary>By last edited date, newest first.</summary>
    LastChanged,
}

/// <summary>
/// Which products to export and in which order, as chosen on the export page
/// (like the options when exporting a bank statement).
/// </summary>
/// <remarks>
/// Every date range is optional and includes both ends. A range with only "from" or
/// only "to" is open on the other side. When a revision date range is set, products
/// without a data sheet are left out, because they have no revision date.
/// </remarks>
/// <param name="SearchText">The search text, or <see langword="null"/>/empty for no search.</param>
/// <param name="Filter">The quick filter.</param>
/// <param name="RevisionFrom">Earliest data sheet revision date.</param>
/// <param name="RevisionTo">Latest data sheet revision date.</param>
/// <param name="AddedFrom">Earliest date the product was added.</param>
/// <param name="AddedTo">Latest date the product was added.</param>
/// <param name="ChangedFrom">Earliest date the product was last edited.</param>
/// <param name="ChangedTo">Latest date the product was last edited.</param>
/// <param name="Sort">The order of the rows.</param>
/// <param name="Location">
/// Only products at this location (upper/lower case ignored), for example one inventory per room;
/// <see langword="null"/>/blank for every location.
/// </param>
public sealed record InventorySelection(
    string? SearchText = null,
    ProductFilter Filter = ProductFilter.All,
    DateOnly? RevisionFrom = null,
    DateOnly? RevisionTo = null,
    DateOnly? AddedFrom = null,
    DateOnly? AddedTo = null,
    DateOnly? ChangedFrom = null,
    DateOnly? ChangedTo = null,
    InventorySort Sort = InventorySort.Name,
    string? Location = null)
{
    /// <summary>Every product, sorted by name.</summary>
    public static InventorySelection Everything { get; } = new();

    /// <summary><see langword="true"/> when nothing is filtered out (the sort order does not matter).</summary>
    public bool IsEverything => Describe() is null;

    /// <summary>
    /// <see langword="true"/> when a date range has "from" after "to", which can never match.
    /// The export page warns about it.
    /// </summary>
    public bool HasReversedRange =>
        RevisionFrom > RevisionTo || AddedFrom > AddedTo || ChangedFrom > ChangedTo;

    /// <summary>The same selection without any date limits (the "Clear dates" button).</summary>
    /// <returns>The selection with every date range removed.</returns>
    public InventorySelection WithoutDates() => this with
    {
        RevisionFrom = null,
        RevisionTo = null,
        AddedFrom = null,
        AddedTo = null,
        ChangedFrom = null,
        ChangedTo = null,
    };

    /// <summary>Returns the selected products in the selected order.</summary>
    /// <param name="products">All products, as listed by <see cref="ListProducts"/>.</param>
    /// <returns>The products to export.</returns>
    public IReadOnlyList<ProductSummary> Apply(IReadOnlyList<ProductSummary> products)
    {
        ArgumentNullException.ThrowIfNull(products);

        var selected = ProductSearch.Filter(products, SearchText, Filter)
            .Where(p => (RevisionFrom is null && RevisionTo is null) || IsBetween(p.DataSheetRevisionDate, RevisionFrom, RevisionTo))
            .Where(p => IsBetween(p.AddedOn, AddedFrom, AddedTo))
            .Where(p => IsBetween(p.LastChangedOn, ChangedFrom, ChangedTo))
            .Where(p => string.IsNullOrWhiteSpace(Location)
                || string.Equals(p.Location, Location.Trim(), StringComparison.OrdinalIgnoreCase));

        return Sorted(selected).ToList();
    }

    /// <summary>
    /// A short text for the file, for example "Needs attention · Search: aspen · Added 2026-11-01 – 2026-11-30",
    /// or <see langword="null"/> when every product is exported.
    /// </summary>
    /// <returns>The description, or <see langword="null"/>.</returns>
    public string? Describe()
    {
        var parts = new List<string>();
        if (Filter == ProductFilter.NeedsAttention)
        {
            parts.Add("Needs attention");
        }
        else if (Filter == ProductFilter.Hazardous)
        {
            parts.Add("Hazardous");
        }

        if (!string.IsNullOrWhiteSpace(Location))
        {
            parts.Add($"Location: {Location.Trim()}");
        }

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            parts.Add($"Search: {SearchText.Trim()}");
        }

        AddRange(parts, "Revision", RevisionFrom, RevisionTo);
        AddRange(parts, "Added", AddedFrom, AddedTo);
        AddRange(parts, "Last edited", ChangedFrom, ChangedTo);

        return parts.Count == 0 ? null : string.Join(" · ", parts);
    }

    private IEnumerable<ProductSummary> Sorted(IEnumerable<ProductSummary> products) => Sort switch
    {
        InventorySort.Supplier => products
            .OrderBy(p => p.Supplier, StringComparer.OrdinalIgnoreCase)
            .ThenBy(p => p.Name, StringComparer.OrdinalIgnoreCase),
        InventorySort.RevisionDate => products
            .OrderBy(p => p.DataSheetRevisionDate is null)
            .ThenBy(p => p.DataSheetRevisionDate)
            .ThenBy(p => p.Name, StringComparer.OrdinalIgnoreCase),
        InventorySort.LastChanged => products
            .OrderByDescending(p => p.LastChangedOn)
            .ThenBy(p => p.Name, StringComparer.OrdinalIgnoreCase),
        _ => products.OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase),
    };

    // Both ends are included; a missing end is open. A missing date never matches a set range.
    private static bool IsBetween(DateOnly? date, DateOnly? from, DateOnly? to) =>
        (from is null || date >= from) && (to is null || date <= to);

    private static void AddRange(List<string> parts, string label, DateOnly? from, DateOnly? to)
    {
        if (from is null && to is null)
        {
            return;
        }

        parts.Add((from, to) switch
        {
            ({ } f, { } t) => $"{label} {Iso(f)} – {Iso(t)}",
            ({ } f, null) => $"{label} from {Iso(f)}",
            _ => $"{label} until {Iso(to!.Value)}",
        });
    }

    private static string Iso(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
