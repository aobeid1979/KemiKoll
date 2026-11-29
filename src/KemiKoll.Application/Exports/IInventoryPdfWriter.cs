namespace KemiKoll.Application.Exports;

/// <summary>
/// Writes the chemical inventory as a printable PDF file.
/// </summary>
/// <remarks>
/// Same content as the Excel export (<see cref="IInventorySpreadsheetWriter"/>), laid out
/// for printing. The PDF library lives in the Infrastructure layer.
/// </remarks>
public interface IInventoryPdfWriter
{
    /// <summary>Writes a table with one row per product, with a title, the export date and the selection above it.</summary>
    /// <param name="sheet">The products, the lines above the table and the columns.</param>
    /// <param name="output">The stream to write the .pdf file to.</param>
    void Write(InventorySheet sheet, Stream output);
}
