using System.Globalization;

using KemiKoll.Application.Products;

namespace KemiKoll.Application.Exports;

/// <summary>
/// Use case: export the chemical inventory (kemikalieförteckning) as an Excel or PDF file,
/// to print, send or keep as a record.
/// </summary>
/// <remarks>
/// Both formats get exactly the same products, columns and lines above the table;
/// only the file format differs.
/// </remarks>
/// <param name="listProducts">Loads the products with their data sheet status.</param>
/// <param name="spreadsheetWriter">Writes the Excel file.</param>
/// <param name="pdfWriter">Writes the PDF file.</param>
/// <param name="timeProvider">Gives today's date for the file name and the file itself.</param>
public sealed class ExportInventory(
    ListProducts listProducts,
    IInventorySpreadsheetWriter spreadsheetWriter,
    IInventoryPdfWriter pdfWriter,
    TimeProvider timeProvider)
{
    /// <summary>The MIME type of .xlsx files.</summary>
    public const string ExcelContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    /// <summary>The MIME type of .pdf files.</summary>
    public const string PdfContentType = "application/pdf";

    /// <summary>Creates the Excel file with the selected products, in the selected order.</summary>
    /// <param name="selection">Which products and in which order. <see langword="null"/> = all, sorted by name.</param>
    /// <param name="columns">Which columns. <see langword="null"/> = the default columns. The product name is always included.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The file, named after today's date.</returns>
    public Task<ExportedFile> ToExcelAsync(
        InventorySelection? selection = null,
        IEnumerable<InventoryColumn>? columns = null,
        CancellationToken cancellationToken = default) =>
        ExportAsync(spreadsheetWriter.Write, "xlsx", ExcelContentType, selection, columns, cancellationToken);

    /// <summary>Creates the PDF file with the selected products, in the selected order.</summary>
    /// <param name="selection">Which products and in which order. <see langword="null"/> = all, sorted by name.</param>
    /// <param name="columns">Which columns. <see langword="null"/> = the default columns. The product name is always included.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The file, named after today's date.</returns>
    public Task<ExportedFile> ToPdfAsync(
        InventorySelection? selection = null,
        IEnumerable<InventoryColumn>? columns = null,
        CancellationToken cancellationToken = default) =>
        ExportAsync(pdfWriter.Write, "pdf", PdfContentType, selection, columns, cancellationToken);

    // The shared steps: load, select, sort, choose columns, then let the format's writer write the file.
    private async Task<ExportedFile> ExportAsync(
        Action<InventorySheet, Stream> write,
        string extension,
        string contentType,
        InventorySelection? selection,
        IEnumerable<InventoryColumn>? columns,
        CancellationToken cancellationToken)
    {
        selection ??= InventorySelection.Everything;

        var allProducts = await listProducts.ExecuteAsync(cancellationToken).ConfigureAwait(false);
        var products = selection.Apply(allProducts);
        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);

        using var output = new MemoryStream();
        write(new InventorySheet(products, today, selection.Describe(), InventoryColumns.Normalize(columns)), output);

        var fileName = $"kemikoll-inventory-{today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}.{extension}";
        return new ExportedFile(fileName, contentType, output.ToArray());
    }
}
