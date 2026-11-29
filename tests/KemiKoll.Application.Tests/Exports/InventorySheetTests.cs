using KemiKoll.Application.Exports;
using KemiKoll.Application.Products;

namespace KemiKoll.Application.Tests.Exports;

public class InventorySheetTests
{
    private static readonly DateOnly Date = new(2026, 11, 29);

    private static readonly ProductSummary Product = new(
        Guid.NewGuid(), "Bensin", "Aspen AB", [], [], false, DataSheetStatus.NotRequired, null, [], []);

    [Fact]
    public void Subtitle_NoSelection() =>
        Assert.Equal("Exported 2026-11-29 · 0 products", new InventorySheet([], Date).Subtitle());

    [Fact]
    public void Subtitle_OneProduct_IsSingular() =>
        Assert.Equal("Exported 2026-11-29 · 1 product", new InventorySheet([Product], Date).Subtitle());

    [Fact]
    public void Subtitle_WithSelection() =>
        Assert.Equal(
            "Exported 2026-11-29 · 2 products · Hazardous",
            new InventorySheet([Product, Product], Date, "Hazardous").Subtitle());
}
