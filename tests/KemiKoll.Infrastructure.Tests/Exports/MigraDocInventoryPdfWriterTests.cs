using KemiKoll.Application.Exports;
using KemiKoll.Application.Products;
using KemiKoll.Infrastructure.Exports;

using UglyToad.PdfPig;

namespace KemiKoll.Infrastructure.Tests.Exports;

public class MigraDocInventoryPdfWriterTests
{
    private static readonly DateOnly ExportDate = new(2026, 11, 29);

    private static ProductSummary Product(string name, string supplier = "Ståhl AB") => new(
        Guid.NewGuid(), name, supplier, ["H224", "H304"], ["GHS02", "GHS08"], true,
        DataSheetStatus.DueForReview, new DateOnly(2021, 3, 10), [], [], new DateOnly(2026, 11, 5), new DateOnly(2026, 11, 20));

    // Writes the PDF and reads it back. Returns the text of each page (words joined by spaces).
    private static List<string> WriteAndReadPages(InventorySheet sheet)
    {
        using var stream = new MemoryStream();
        new MigraDocInventoryPdfWriter().Write(sheet, stream);

        stream.Position = 0;
        using var pdf = PdfDocument.Open(stream);
        return pdf.GetPages().Select(page =>
        {
            Assert.True(page.Width > page.Height, "The page should be A4 landscape.");
            return string.Join(" ", page.GetWords().Select(word => word.Text));
        }).ToList();
    }

    [Fact]
    public void Write_TitleSubtitleHeadersAndRows_WithSwedishLetters()
    {
        var sheet = new InventorySheet([Product("Skärolja"), Product("Aspen 4T Bensin", "Lantmännen Aspen AB")], ExportDate, "Hazardous");

        var text = Assert.Single(WriteAndReadPages(sheet));

        Assert.Contains("Chemical inventory (kemikalieförteckning)", text, StringComparison.Ordinal);
        Assert.Contains("Exported 2026-11-29 · 2 products · Hazardous", text, StringComparison.Ordinal);
        Assert.Contains("Hazard statements", text, StringComparison.Ordinal);
        Assert.Contains("Skärolja", text, StringComparison.Ordinal);
        Assert.Contains("Lantmännen Aspen AB", text, StringComparison.Ordinal);
        Assert.Contains("H224, H304", text, StringComparison.Ordinal);
        Assert.Contains("Due for review", text, StringComparison.Ordinal);
        Assert.Contains("2021-03-10", text, StringComparison.Ordinal);
        Assert.Contains("Page 1 of 1", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Write_ChosenColumns_OnlyThose()
    {
        InventoryColumn[] columns = [InventoryColumn.Product, InventoryColumn.LastEdited];
        var sheet = new InventorySheet([Product("Skärolja")], ExportDate, Columns: columns);

        var text = Assert.Single(WriteAndReadPages(sheet));

        Assert.Contains("Last edited", text, StringComparison.Ordinal);
        Assert.Contains("2026-11-20", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Supplier", text, StringComparison.Ordinal);
        Assert.DoesNotContain("H224", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Write_ManyProducts_SeveralPagesWithHeaderOnEach()
    {
        var products = Enumerable.Range(1, 80).Select(i => Product($"Produkt {i:00}")).ToList();

        var pages = WriteAndReadPages(new InventorySheet(products, ExportDate));

        Assert.True(pages.Count >= 2, $"Expected several pages, got {pages.Count}.");
        Assert.All(pages, page => Assert.Contains("Supplier", page, StringComparison.Ordinal));
        Assert.Contains($"Page {pages.Count} of {pages.Count}", pages[^1], StringComparison.Ordinal);
        Assert.Contains("Produkt 80", pages[^1], StringComparison.Ordinal);
    }

    [Fact]
    public void Write_NoProducts_StillValidPdf()
    {
        var text = Assert.Single(WriteAndReadPages(new InventorySheet([], ExportDate)));

        Assert.Contains("Exported 2026-11-29 · 0 products", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Write_Pictograms_AreImages_OnePerCode()
    {
        // Two products with two pictograms each (GHS02, GHS08) → four images, and no "GHS02" text.
        var sheet = new InventorySheet([Product("Skärolja"), Product("Bensin")], ExportDate);

        using var stream = new MemoryStream();
        new MigraDocInventoryPdfWriter().Write(sheet, stream);
        stream.Position = 0;
        using var pdf = PdfDocument.Open(stream);
        var page = pdf.GetPage(1);

        Assert.Equal(4, page.GetImages().Count());
        Assert.DoesNotContain("GHS02", page.Text, StringComparison.Ordinal);
    }

    [Fact]
    public void Write_UnknownPictogramCode_IsWrittenAsText()
    {
        var product = Product("Skärolja") with { PictogramCodes = ["GHS99"] };

        var text = Assert.Single(WriteAndReadPages(new InventorySheet([product], ExportDate)));

        Assert.Contains("GHS99", text, StringComparison.Ordinal);
    }
}
