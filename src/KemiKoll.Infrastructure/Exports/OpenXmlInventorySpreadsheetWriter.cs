using System.Globalization;

using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

using KemiKoll.Application.Exports;
using KemiKoll.Application.Products;

namespace KemiKoll.Infrastructure.Exports;

/// <summary>
/// Writes the chemical inventory as an .xlsx file with the Open XML SDK (Microsoft, MIT license).
/// </summary>
/// <remarks>
/// Layout of the single sheet "Inventory":
/// <code>
/// Row 1  Chemical inventory (kemikalieförteckning)          (title)
/// Row 2  Exported 2026-11-23 · 11 products · Needs attention   (the selection, when filtered)
/// Row 4  Product | Supplier | Hazard statements | …          (the chosen columns; bold, filter buttons)
/// Row 5… one row per product                                 (header stays visible when scrolling)
/// </code>
/// Text is written as inline strings, so the file needs no shared-string table.
/// </remarks>
public sealed class OpenXmlInventorySpreadsheetWriter : IInventorySpreadsheetWriter
{
    private const int HeaderRow = 4;

    // Style indexes into the CellFormats created in CreateStylesheet.
    private const uint NormalStyle = 0;
    private const uint HeaderStyle = 1;
    private const uint DateStyle = 2;
    private const uint TitleStyle = 3;

    // Column width in Excel (about the number of characters).
    private static double Width(InventoryColumn column) => column switch
    {
        InventoryColumn.Product => 32,
        InventoryColumn.Supplier => 28,
        InventoryColumn.HazardStatements => 24,
        InventoryColumn.Pictograms => 22,
        InventoryColumn.Hazardous => 11,
        InventoryColumn.DataSheet => 16,
        _ => 14, // the date columns
    };

    /// <inheritdoc/>
    public void Write(InventorySheet sheet, Stream output)
    {
        ArgumentNullException.ThrowIfNull(sheet);
        ArgumentNullException.ThrowIfNull(output);

        var products = sheet.Products;
        var columns = sheet.ColumnsToWrite;

        using var document = SpreadsheetDocument.Create(output, SpreadsheetDocumentType.Workbook);
        var workbookPart = document.AddWorkbookPart();
        workbookPart.Workbook = new Workbook();

        var stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
        stylesPart.Stylesheet = CreateStylesheet();

        var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
        var sheetData = new SheetData();

        var exported = sheet.ExportDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var subtitle = sheet.Selection is null
            ? $"Exported {exported} · {products.Count} products"
            : $"Exported {exported} · {products.Count} products · {sheet.Selection}";
        sheetData.Append(
            NewRow(1, TextCell("A1", "Chemical inventory (kemikalieförteckning)", TitleStyle)),
            NewRow(2, TextCell("A2", subtitle, NormalStyle)),
            NewRow(HeaderRow, columns.Select((column, i) => TextCell(Reference(i, HeaderRow), InventoryColumns.Header(column), HeaderStyle))));

        var rowNumber = HeaderRow;
        foreach (var product in products)
        {
            rowNumber++;
            sheetData.Append(NewRow(rowNumber, ProductCells(product, columns, rowNumber)));
        }

        // Element order inside <worksheet> is fixed by the file format: views, columns, data, filter.
        worksheetPart.Worksheet = new Worksheet(
            new SheetViews(FrozenHeaderView()),
            new Columns(columns.Select((column, i) => new Column
            {
                Min = (uint)(i + 1),
                Max = (uint)(i + 1),
                Width = Width(column),
                CustomWidth = true,
            })),
            sheetData,
            new AutoFilter { Reference = $"A{HeaderRow}:{Reference(columns.Count - 1, rowNumber)}" });

        workbookPart.Workbook.AppendChild(new Sheets(new Sheet
        {
            Id = workbookPart.GetIdOfPart(worksheetPart),
            SheetId = 1,
            Name = "Inventory",
        }));
    }

    // One cell per chosen column. Date columns hold real dates; an empty date leaves the cell out.
    private static IEnumerable<Cell> ProductCells(ProductSummary product, IReadOnlyList<InventoryColumn> columns, int row)
    {
        for (var i = 0; i < columns.Count; i++)
        {
            var column = columns[i];
            if (!InventoryColumns.IsDate(column))
            {
                yield return TextCell(Reference(i, row), InventoryColumns.Text(product, column), NormalStyle);
            }
            else if (InventoryColumns.Date(product, column) is { } date)
            {
                yield return DateCell(Reference(i, row), date);
            }
        }
    }

    private static Row NewRow(int number, params IEnumerable<Cell> cells) =>
        new(cells) { RowIndex = (uint)number };

    private static Cell TextCell(string reference, string text, uint style) => new()
    {
        CellReference = reference,
        DataType = CellValues.InlineString,
        InlineString = new InlineString(new Text(text) { Space = SpaceProcessingModeValues.Preserve }),
        StyleIndex = style,
    };

    // Excel stores dates as numbers (days since 1900); the date style shows them as dates.
    private static Cell DateCell(string reference, DateOnly date) => new()
    {
        CellReference = reference,
        CellValue = new CellValue(date.ToDateTime(TimeOnly.MinValue).ToOADate()),
        StyleIndex = DateStyle,
    };

    // "A4", "G15" …: column index 0 = A. The inventory has fewer than 26 columns.
    private static string Reference(int columnIndex, int row) =>
        $"{(char)('A' + columnIndex)}{row.ToString(CultureInfo.InvariantCulture)}";

    // Keeps rows 1–4 (title and column headers) visible while scrolling.
    private static SheetView FrozenHeaderView() => new(
        new Pane
        {
            VerticalSplit = HeaderRow,
            TopLeftCell = $"A{HeaderRow + 1}",
            ActivePane = PaneValues.BottomLeft,
            State = PaneStateValues.Frozen,
        },
        new Selection { Pane = PaneValues.BottomLeft })
    {
        WorkbookViewId = 0,
    };

    private static Stylesheet CreateStylesheet() => new(
        new Fonts(
            new Font(new FontSize { Val = 11 }, new FontName { Val = "Calibri" }),
            new Font(new Bold(), new FontSize { Val = 11 }, new FontName { Val = "Calibri" }),
            new Font(new Bold(), new FontSize { Val = 14 }, new FontName { Val = "Calibri" })),
        // The first two fills are required by Excel (none and gray125).
        new Fills(
            new Fill(new PatternFill { PatternType = PatternValues.None }),
            new Fill(new PatternFill { PatternType = PatternValues.Gray125 })),
        new Borders(new Border()),
        new CellFormats(
            new CellFormat { FontId = 0 },                                              // NormalStyle
            new CellFormat { FontId = 1, ApplyFont = true },                            // HeaderStyle
            new CellFormat { FontId = 0, NumberFormatId = 14, ApplyNumberFormat = true }, // DateStyle (built-in date format)
            new CellFormat { FontId = 2, ApplyFont = true }));                          // TitleStyle
}
