using KemiKoll.Application.Exports;
using KemiKoll.Application.Products;

namespace KemiKoll.Application.Tests.Exports;

public class InventoryDateSpansTests
{
    private static ProductSummary Product(DateOnly? revision, DateOnly added, DateOnly changed) =>
        new(Guid.NewGuid(), "P", "S", [], [], false, DataSheetStatus.NotRequired, revision, [], [], added, changed);

    [Fact]
    public void From_FindsEarliestAndLatestOfEachKind()
    {
        IReadOnlyList<ProductSummary> products =
        [
            Product(new(2019, 4, 1), new(2026, 11, 23), new(2026, 11, 23)),
            Product(null, new(2026, 11, 29), new(2026, 11, 29)),
            Product(new(2025, 6, 10), new(2026, 11, 23), new(2026, 11, 27)),
        ];

        var spans = InventoryDateSpans.From(products);

        Assert.Equal(new DateSpan(new(2019, 4, 1), new(2025, 6, 10)), spans.Revision);
        Assert.Equal(new DateSpan(new(2026, 11, 23), new(2026, 11, 29)), spans.Added);
        Assert.Equal(new DateSpan(new(2026, 11, 23), new(2026, 11, 29)), spans.Changed);
    }

    [Fact]
    public void From_NoDataSheets_RevisionIsNull()
    {
        var spans = InventoryDateSpans.From([Product(null, new(2026, 11, 23), new(2026, 11, 23))]);

        Assert.Null(spans.Revision);
        Assert.NotNull(spans.Added);
    }

    [Fact]
    public void From_NoProducts_AllNull() =>
        Assert.Equal(new InventoryDateSpans(null, null, null), InventoryDateSpans.From([]));
}
