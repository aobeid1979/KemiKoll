using System.Globalization;

using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;

using SDBkoll.Application.Exports;
using SDBkoll.Application.Products;

namespace SDBkoll.Infrastructure.Exports;

/// <summary>
/// Writes the chemical inventory as a printable PDF with MigraDoc / PDFsharp (MIT license).
/// </summary>
/// <remarks>
/// A4 landscape, so seven or more columns fit. Layout:
/// <code>
/// Chemical inventory (kemikalieförteckning)            (title)
/// Exported 2026-11-29 · 11 products · Hazardous        (the same line as row 2 in Excel)
/// ┌ Product ┬ Supplier ┬ … ┐                          (header row, repeated on every page)
/// │ …       │ …        │ ◇◇│                          (pictograms as images)
/// SDBkoll                                  Page 1 of 2 (footer)
/// </code>
/// The column widths are shares of the page width, so any set of chosen columns fills the page.
/// </remarks>
public sealed class MigraDocInventoryPdfWriter : IInventoryPdfWriter
{
    // A4 landscape is 29.7 cm wide; 1.5 cm margins leave 26.7 cm for the table.
    private const double PageMarginCm = 1.5;
    private const double TableWidthCm = 29.7 - (2 * PageMarginCm);

    // Pictograms are drawn 0.8 cm wide: big enough to recognise, small enough for four in a row.
    private const double PictogramSizeCm = 0.8;

    // How much of the width each column gets, compared with the others.
    private static double Share(InventoryColumn column) => column switch
    {
        InventoryColumn.Product => 3.2,
        InventoryColumn.Supplier => 2.8,
        InventoryColumn.Location => 2.0,
        InventoryColumn.HazardStatements => 2.4,
        InventoryColumn.Pictograms => 2.6, // room for four pictogram images side by side
        InventoryColumn.Hazardous => 1.1,
        InventoryColumn.DataSheet => 1.6,
        _ => 1.4, // the date columns
    };

    /// <inheritdoc/>
    public void Write(InventorySheet sheet, Stream output)
    {
        ArgumentNullException.ThrowIfNull(sheet);
        ArgumentNullException.ThrowIfNull(output);

        EmbeddedFontResolver.Register();

        var document = CreateDocument(sheet);
        var renderer = new PdfDocumentRenderer { Document = document };
        renderer.RenderDocument();
        renderer.PdfDocument.Save(output, closeStream: false);
    }

    private static Document CreateDocument(InventorySheet sheet)
    {
        var document = new Document();
        document.Info.Title = "Chemical inventory";
        document.Info.Subject = "Kemikalieförteckning exported from SDBkoll";

        var normal = document.Styles[StyleNames.Normal]!;
        normal.Font.Name = EmbeddedFontResolver.FamilyName;
        normal.Font.Size = 9;

        var section = document.AddSection();
        var page = section.PageSetup;
        page.PageFormat = PageFormat.A4;
        page.Orientation = Orientation.Landscape;
        page.TopMargin = Unit.FromCentimeter(PageMarginCm);
        page.BottomMargin = Unit.FromCentimeter(PageMarginCm + 0.5);
        page.LeftMargin = Unit.FromCentimeter(PageMarginCm);
        page.RightMargin = Unit.FromCentimeter(PageMarginCm);

        AddFooter(section);

        var title = section.AddParagraph("Chemical inventory (kemikalieförteckning)");
        title.Format.Font.Size = 16;
        title.Format.Font.Bold = true;
        title.Format.SpaceAfter = Unit.FromPoint(4);

        var subtitle = section.AddParagraph(sheet.Subtitle());
        subtitle.Format.Font.Color = Colors.DimGray;
        subtitle.Format.SpaceAfter = Unit.FromPoint(10);

        AddTable(section, sheet.Products, sheet.ColumnsToWrite);
        return document;
    }

    private static void AddTable(Section section, IReadOnlyList<ProductSummary> products, IReadOnlyList<InventoryColumn> columns)
    {
        var table = section.AddTable();
        table.Borders.Width = 0.5;
        table.Borders.Color = Colors.LightGray;
        table.Rows.LeftIndent = 0;
        table.TopPadding = Unit.FromPoint(2);
        table.BottomPadding = Unit.FromPoint(2);

        var totalShare = columns.Sum(Share);
        foreach (var column in columns)
        {
            table.AddColumn(Unit.FromCentimeter(TableWidthCm * Share(column) / totalShare));
        }

        // HeadingFormat repeats the header row at the top of every page.
        var header = table.AddRow();
        header.HeadingFormat = true;
        header.Format.Font.Bold = true;
        header.Shading.Color = Colors.WhiteSmoke;
        for (var i = 0; i < columns.Count; i++)
        {
            header.Cells[i].AddParagraph(InventoryColumns.Header(columns[i]));
        }

        foreach (var product in products)
        {
            var row = table.AddRow();
            for (var i = 0; i < columns.Count; i++)
            {
                if (columns[i] == InventoryColumn.Pictograms)
                {
                    AddPictograms(row.Cells[i], product.PictogramCodes);
                }
                else
                {
                    row.Cells[i].AddParagraph(CellText(product, columns[i]));
                }
            }
        }
    }

    // The red diamonds side by side, like on the label; an unknown code is written as text.
    private static void AddPictograms(Cell cell, IReadOnlyList<string> codes)
    {
        var paragraph = cell.AddParagraph();
        foreach (var code in codes)
        {
            if (PictogramImages.ImageName(code) is { } imageName)
            {
                var image = paragraph.AddImage(imageName);
                image.Width = Unit.FromCentimeter(PictogramSizeCm);
                image.LockAspectRatio = true;
            }
            else
            {
                paragraph.AddText(code);
            }

            paragraph.AddText(" ");
        }
    }

    // Dates as ISO text (2026-11-29), like the rest of SDBkoll; an empty date gives an empty cell.
    private static string CellText(ProductSummary product, InventoryColumn column) =>
        InventoryColumns.IsDate(column)
            ? InventoryColumns.Date(product, column)?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty
            : InventoryColumns.Text(product, column);

    private static void AddFooter(Section section)
    {
        var footer = section.Footers.Primary.AddParagraph();
        footer.Format.Font.Size = 8;
        footer.Format.Font.Color = Colors.Gray;
        footer.Format.AddTabStop(Unit.FromCentimeter(TableWidthCm), TabAlignment.Right);
        footer.AddText("SDBkoll");
        footer.AddTab();
        footer.AddText("Page ");
        footer.AddPageField();
        footer.AddText(" of ");
        footer.AddNumPagesField();
    }
}
