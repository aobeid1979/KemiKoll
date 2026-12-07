using KemiKoll.Application.Products;
using KemiKoll.Domain.Products;

namespace KemiKoll.Application.Tests.Products;

public class ListLocationsTests
{
    private readonly FakeProductRepository _products = new();
    private readonly ListLocations _listLocations;

    public ListLocationsTests() => _listLocations = new ListLocations(_products);

    private void Add(string? location) =>
        _products.Products.Add(ChemicalProduct.Create("Product", "Supplier", location: location));

    [Fact]
    public async Task ExecuteAsync_NoProducts_IsEmpty() => Assert.Empty(await _listLocations.ExecuteAsync());

    [Fact]
    public async Task ExecuteAsync_EachLocationOnce_SortedAndWithoutBlanks()
    {
        Add("Workshop");
        Add("Paint room");
        Add(null);
        Add("Workshop");
        Add("chemical cabinet 1");

        string[] expected = ["chemical cabinet 1", "Paint room", "Workshop"];
        Assert.Equal(expected, await _listLocations.ExecuteAsync());
    }

    [Fact]
    public async Task ExecuteAsync_DifferentCase_IsOneLocation_WithTheMostUsedSpelling()
    {
        Add("paint room");
        Add("Paint room");
        Add("Paint room");

        Assert.Equal("Paint room", Assert.Single(await _listLocations.ExecuteAsync()));
    }
}
