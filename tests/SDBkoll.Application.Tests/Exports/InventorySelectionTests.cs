using SDBkoll.Application.Exports;
using SDBkoll.Application.Products;

namespace SDBkoll.Application.Tests.Exports;

public class InventorySelectionTests
{
    private static ProductSummary Product(
        string name,
        string supplier,
        DateOnly? revision,
        DateOnly added,
        DateOnly changed) =>
        new(Guid.NewGuid(), name, supplier, ["H225"], ["GHS02"], true,
            revision is null ? DataSheetStatus.Missing : DataSheetStatus.UpToDate, revision, [], [], added, changed);

    // Aceton: old sheet, added long ago, edited recently. Bensin: new sheet, added this month. Lack: no sheet.
    private static readonly ProductSummary Aceton = Product("Aceton", "Kemetyl AB", new(2021, 5, 1), new(2026, 1, 10), new(2026, 11, 20));
    private static readonly ProductSummary Bensin = Product("Bensin", "Aspen AB", new(2025, 3, 10), new(2026, 11, 5), new(2026, 11, 5));
    private static readonly ProductSummary Lack = Product("Lack", "Beckers AB", null, new(2026, 6, 1), new(2026, 6, 1));
    private static readonly IReadOnlyList<ProductSummary> All = [Aceton, Bensin, Lack];

    private static void AssertNames(InventorySelection selection, params string[] expected) =>
        Assert.Equal(expected, selection.Apply(All).Select(p => p.Name));

    [Fact]
    public void Everything_AllProductsByNameAndNoDescription()
    {
        AssertNames(InventorySelection.Everything, "Aceton", "Bensin", "Lack");
        Assert.True(InventorySelection.Everything.IsEverything);
        Assert.Null(InventorySelection.Everything.Describe());
    }

    [Fact]
    public void RevisionRange_IncludesBothEnds_AndLeavesOutProductsWithoutSheet() =>
        AssertNames(new InventorySelection(RevisionFrom: new(2021, 5, 1), RevisionTo: new(2025, 3, 10)), "Aceton", "Bensin");

    [Fact]
    public void RevisionTo_Only_IsOpenAtTheStart() =>
        AssertNames(new InventorySelection(RevisionTo: new(2022, 12, 31)), "Aceton");

    [Fact]
    public void AddedFrom_ThisMonth() =>
        AssertNames(new InventorySelection(AddedFrom: new(2026, 11, 1)), "Bensin");

    [Fact]
    public void ChangedRange() =>
        AssertNames(new InventorySelection(ChangedFrom: new(2026, 11, 15), ChangedTo: new(2026, 11, 30)), "Aceton");

    [Fact]
    public void DateRangeAndSearch_BothMustMatch() =>
        AssertNames(new InventorySelection("kemetyl", AddedFrom: new(2026, 11, 1)));

    [Fact]
    public void SortBySupplier() =>
        AssertNames(new InventorySelection(Sort: InventorySort.Supplier), "Bensin", "Lack", "Aceton");

    [Fact]
    public void SortByRevisionDate_OldestFirst_WithoutSheetLast() =>
        AssertNames(new InventorySelection(Sort: InventorySort.RevisionDate), "Aceton", "Bensin", "Lack");

    [Fact]
    public void SortByLastChanged_NewestFirst() =>
        AssertNames(new InventorySelection(Sort: InventorySort.LastChanged), "Aceton", "Bensin", "Lack");

    [Fact]
    public void SortOnly_IsStillEverything() =>
        Assert.True(new InventorySelection(Sort: InventorySort.Supplier).IsEverything);

    [Theory]
    [InlineData(null, ProductFilter.NeedsAttention, "Needs attention")]
    [InlineData("  h225 ", ProductFilter.All, "Search: h225")]
    [InlineData("aspen", ProductFilter.NeedsAttention, "Needs attention · Search: aspen")]
    public void Describe_NamesFilterAndSearch(string? text, ProductFilter filter, string expected)
    {
        var selection = new InventorySelection(text, filter);

        Assert.False(selection.IsEverything);
        Assert.Equal(expected, selection.Describe());
    }

    [Fact]
    public void Describe_DateRanges()
    {
        var selection = new InventorySelection(
            RevisionTo: new(2022, 12, 31),
            AddedFrom: new(2026, 11, 1),
            ChangedFrom: new(2026, 11, 1),
            ChangedTo: new(2026, 11, 30));

        Assert.Equal(
            "Revision until 2022-12-31 · Added from 2026-11-01 · Last edited 2026-11-01 – 2026-11-30",
            selection.Describe());
    }

    [Fact]
    public void HasReversedRange_FromAfterTo()
    {
        Assert.True(new InventorySelection(AddedFrom: new(2026, 12, 1), AddedTo: new(2026, 11, 1)).HasReversedRange);
        Assert.False(new InventorySelection(AddedFrom: new(2026, 11, 1), AddedTo: new(2026, 11, 1)).HasReversedRange);
        Assert.False(new InventorySelection(AddedFrom: new(2026, 11, 1)).HasReversedRange);
    }

    [Fact]
    public void WithoutDates_KeepsFilterSearchAndSort()
    {
        var selection = new InventorySelection("aspen", ProductFilter.Hazardous, RevisionTo: new(2020, 1, 1), AddedFrom: new(2026, 1, 1), Sort: InventorySort.Supplier);

        var cleared = selection.WithoutDates();

        Assert.Equal(new InventorySelection("aspen", ProductFilter.Hazardous, Sort: InventorySort.Supplier), cleared);
    }

    [Fact]
    public void Location_OnlyThatLocation_IgnoringCase()
    {
        IReadOnlyList<ProductSummary> products =
        [
            Aceton with { Location = "Paint room" },
            Bensin with { Location = "Workshop" },
            Lack,
        ];

        var selected = new InventorySelection(Location: " paint ROOM ").Apply(products);

        Assert.Equal("Aceton", Assert.Single(selected).Name);
    }

    [Fact]
    public void Location_Blank_IsEveryLocation()
    {
        Assert.True(new InventorySelection(Location: " ").IsEverything);
        AssertNames(new InventorySelection(Location: ""), "Aceton", "Bensin", "Lack");
    }

    [Fact]
    public void Describe_Location() =>
        Assert.Equal("Hazardous · Location: Paint room", new InventorySelection(Filter: ProductFilter.Hazardous, Location: "Paint room").Describe());
}
