using KemiKoll.Application.Documents;
using KemiKoll.Application.Exports;
using KemiKoll.Application.Products;
using KemiKoll.Application.SafetyDataSheets;
using KemiKoll.Infrastructure.Documents;
using KemiKoll.Infrastructure.Exports;
using KemiKoll.Infrastructure.Persistence;
using KemiKoll.Infrastructure.Products;
using KemiKoll.Infrastructure.SafetyDataSheets;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace KemiKoll.Infrastructure;

/// <summary>
/// Registers the Infrastructure services (storage) in the application's service container.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers the PDF reader, the Excel and PDF writers, the repositories and the data sheet file store: PostgreSQL when a connection string
    /// is given, otherwise the in-memory versions.
    /// </summary>
    /// <param name="services">The service collection of the application.</param>
    /// <param name="connectionString">
    /// The PostgreSQL connection string, or <see langword="null"/>/empty to keep data in memory.
    /// In memory, all data is lost when the application stops.
    /// </param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string? connectionString)
    {
        ArgumentNullException.ThrowIfNull(services);

        // The clock, unless the application registered its own (the file store records when a file was stored).
        services.TryAddSingleton(TimeProvider.System);

        // Reading PDF files does not depend on the storage choice. No state, so one shared instance.
        services.AddSingleton<IPdfTextReader, PdfPigTextReader>();

        // Writing Excel and PDF files does not depend on the storage choice either.
        services.AddSingleton<IInventorySpreadsheetWriter, OpenXmlInventorySpreadsheetWriter>();
        services.AddSingleton<IInventoryPdfWriter, MigraDocInventoryPdfWriter>();

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            // One shared instance each, so all users see the same data while the app runs.
            services.AddSingleton<IProductRepository, InMemoryProductRepository>();
            services.AddSingleton<ISafetyDataSheetRepository, InMemorySafetyDataSheetRepository>();
            services.AddSingleton<IDataSheetFileStore, InMemoryDataSheetFileStore>();
            return services;
        }

        // A factory instead of one shared context: each repository call gets its own context.
        services.AddDbContextFactory<KemiKollDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IProductRepository, EfProductRepository>();
        services.AddScoped<ISafetyDataSheetRepository, EfSafetyDataSheetRepository>();
        services.AddScoped<IDataSheetFileStore, EfDataSheetFileStore>();
        return services;
    }
}
