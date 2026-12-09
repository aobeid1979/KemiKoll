using SDBkoll.Application.Exports;
using SDBkoll.Application.Products;

namespace SDBkoll.Application.Tests.Exports;

public class InventoryColumnsTests
{
    private static readonly ProductSummary Bensin = new(
        Guid.NewGuid(), "Bensin", "Aspen AB", ["H224", "H304"], ["GHS02", "GHS08"], true,
        DataSheetStatus.DueForReview, new DateOnly(2021, 3, 10), [], [], new DateOnly(2026, 11, 5), new DateOnly(2026, 11, 20), "Paint room");

    [Fact]
    public void Normalize_Null_GivesDefaultColumns() =>
        Assert.Equal(InventoryColumns.Default, InventoryColumns.Normalize(null));

    [Fact]
    public void Normalize_AddsProduct_RemovesDuplicatesAndUnknown_AndUsesFileOrder()
    {
        InventoryColumn[] chosen = [InventoryColumn.LastEdited, InventoryColumn.Supplier, InventoryColumn.Supplier, (InventoryColumn)99];

        InventoryColumn[] expected = [InventoryColumn.Product, InventoryColumn.Supplier, InventoryColumn.LastEdited];
        Assert.Equal(expected, InventoryColumns.Normalize(chosen));
    }

    [Fact]
    public void Normalize_Empty_GivesOnlyProduct() =>
        Assert.Equal(InventoryColumn.Product, Assert.Single(InventoryColumns.Normalize([])));

    [Theory]
    [InlineData(InventoryColumn.Product, "Bensin")]
    [InlineData(InventoryColumn.Supplier, "Aspen AB")]
    [InlineData(InventoryColumn.Location, "Paint room")]
    [InlineData(InventoryColumn.HazardStatements, "H224, H304")]
    [InlineData(InventoryColumn.Pictograms, "GHS02, GHS08")]
    [InlineData(InventoryColumn.Hazardous, "Yes")]
    [InlineData(InventoryColumn.DataSheet, "Due for review")]
    public void Text_ForTextColumns(InventoryColumn column, string expected) =>
        Assert.Equal(expected, InventoryColumns.Text(Bensin, column));

    [Fact]
    public void Date_ForDateColumns()
    {
        Assert.Equal(new DateOnly(2021, 3, 10), InventoryColumns.Date(Bensin, InventoryColumn.RevisionDate));
        Assert.Equal(new DateOnly(2026, 11, 5), InventoryColumns.Date(Bensin, InventoryColumn.Added));
        Assert.Equal(new DateOnly(2026, 11, 20), InventoryColumns.Date(Bensin, InventoryColumn.LastEdited));
        Assert.Null(InventoryColumns.Date(Bensin, InventoryColumn.Supplier));
    }

    [Fact]
    public void Text_NoLocation_IsEmpty() =>
        Assert.Equal(string.Empty, InventoryColumns.Text(Bensin with { Location = null }, InventoryColumn.Location));

    [Fact]
    public void EveryColumn_HasAHeader() =>
        Assert.All(InventoryColumns.All, column => Assert.False(string.IsNullOrWhiteSpace(InventoryColumns.Header(column))));
}
