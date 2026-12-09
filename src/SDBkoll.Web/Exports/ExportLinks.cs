using System.Globalization;

using Microsoft.AspNetCore.WebUtilities;

using SDBkoll.Application.Exports;
using SDBkoll.Application.Products;

namespace SDBkoll.Web.Exports;

/// <summary>
/// Builds the download addresses of the export page, for example
/// <c>products/export.pdf?filter=Hazardous&amp;addedFrom=2026-11-01&amp;columns=Product&amp;columns=Supplier</c>.
/// </summary>
/// <remarks>The parameter names are the ones <see cref="ExportQuery"/> reads.</remarks>
internal static class ExportLinks
{
    /// <summary>The download address of the Excel file.</summary>
    public static string Excel(InventorySelection selection, IEnumerable<InventoryColumn> columns) =>
        Build("products/export.xlsx", selection, columns);

    /// <summary>The download address of the PDF file.</summary>
    public static string Pdf(InventorySelection selection, IEnumerable<InventoryColumn> columns) =>
        Build("products/export.pdf", selection, columns);

    private static string Build(string path, InventorySelection selection, IEnumerable<InventoryColumn> columns)
    {
        var query = new List<KeyValuePair<string, string?>>();
        if (!string.IsNullOrWhiteSpace(selection.SearchText))
        {
            query.Add(new("q", selection.SearchText.Trim()));
        }

        if (!string.IsNullOrWhiteSpace(selection.Location))
        {
            query.Add(new("location", selection.Location.Trim()));
        }

        if (selection.Filter != ProductFilter.All)
        {
            query.Add(new("filter", selection.Filter.ToString()));
        }

        AddDate(query, "revisionFrom", selection.RevisionFrom);
        AddDate(query, "revisionTo", selection.RevisionTo);
        AddDate(query, "addedFrom", selection.AddedFrom);
        AddDate(query, "addedTo", selection.AddedTo);
        AddDate(query, "changedFrom", selection.ChangedFrom);
        AddDate(query, "changedTo", selection.ChangedTo);

        if (selection.Sort != InventorySort.Name)
        {
            query.Add(new("sort", selection.Sort.ToString()));
        }

        // Always sent, so the file has exactly the ticked columns (Product is always one of them).
        query.AddRange(InventoryColumns.Normalize(columns).Select(column => new KeyValuePair<string, string?>("columns", column.ToString())));

        return QueryHelpers.AddQueryString(path, query);
    }

    private static void AddDate(List<KeyValuePair<string, string?>> query, string name, DateOnly? date)
    {
        if (date is { } value)
        {
            query.Add(new(name, value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
        }
    }
}
