using KemiKoll.Domain.Products;
using KemiKoll.Domain.SafetyDataSheets;
using KemiKoll.Infrastructure.Products;
using KemiKoll.Infrastructure.SafetyDataSheets;

namespace KemiKoll.Infrastructure.Tests.Repositories;

/// <summary>
/// Stores and loads data sheet PDF files in a real PostgreSQL database.
/// </summary>
[Collection(PostgreSqlTestGroup.Name)]
public sealed class EfDataSheetFileStoreTests(PostgreSqlFixture database) : IAsyncLifetime
{
    private static readonly byte[] Pdf = "%PDF-1.7\nfirst version"u8.ToArray();
    private static readonly byte[] NewerPdf = "%PDF-1.7\nsecond version"u8.ToArray();

    private readonly EfProductRepository _products = new(database.ContextFactory);
    private readonly EfSafetyDataSheetRepository _sheets = new(database.ContextFactory);
    private readonly EfDataSheetFileStore _files = new(database.ContextFactory, TimeProvider.System);

    public Task InitializeAsync() => database.ResetAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    // A file needs an existing data sheet (foreign key), which needs an existing product.
    private async Task<SafetyDataSheet> AddSheetAsync()
    {
        var product = ChemicalProduct.Create("Acetone", "Kemetyl AB");
        await _products.AddAsync(product);
        var sheet = SafetyDataSheet.Create(product.Id, new DateOnly(2025, 3, 10), "sv", "acetone.pdf");
        await _sheets.AddAsync(sheet);
        return sheet;
    }

    [Fact]
    public async Task SaveAndGet_ReturnsTheSameBytes()
    {
        var sheet = await AddSheetAsync();

        await _files.SaveAsync(sheet.Id, Pdf);

        Assert.Equal(Pdf, await _files.GetAsync(sheet.Id));
    }

    [Fact]
    public async Task Get_NoFile_ReturnsNull()
    {
        var sheet = await AddSheetAsync();

        Assert.Null(await _files.GetAsync(sheet.Id));
    }

    [Fact]
    public async Task Save_Again_ReplacesTheFile()
    {
        var sheet = await AddSheetAsync();
        await _files.SaveAsync(sheet.Id, Pdf);

        await _files.SaveAsync(sheet.Id, NewerPdf);

        Assert.Equal(NewerPdf, await _files.GetAsync(sheet.Id));
    }

    [Fact]
    public async Task WhichHaveFiles_ReturnsOnlyIdsWithAFile()
    {
        var withFile = await AddSheetAsync();
        var withoutFile = await AddSheetAsync();
        await _files.SaveAsync(withFile.Id, Pdf);

        var ids = await _files.WhichHaveFilesAsync([withFile.Id, withoutFile.Id]);

        Assert.Equal(withFile.Id, Assert.Single(ids));
    }

    [Fact]
    public async Task Delete_RemovesTheFile()
    {
        var sheet = await AddSheetAsync();
        await _files.SaveAsync(sheet.Id, Pdf);

        await _files.DeleteAsync(sheet.Id);

        Assert.Null(await _files.GetAsync(sheet.Id));
    }

    [Fact]
    public async Task DeletingTheDataSheet_DeletesItsFile()
    {
        var sheet = await AddSheetAsync();
        await _files.SaveAsync(sheet.Id, Pdf);

        await _sheets.DeleteAsync(sheet.Id);

        Assert.Null(await _files.GetAsync(sheet.Id));
    }

    [Fact]
    public async Task DeletingTheProduct_DeletesItsDataSheetFiles()
    {
        var sheet = await AddSheetAsync();
        await _files.SaveAsync(sheet.Id, Pdf);

        await _products.DeleteAsync(sheet.ProductId);

        Assert.Null(await _files.GetAsync(sheet.Id));
    }
}
