using Microsoft.Net.Http.Headers;

using SDBkoll.Application.Documents;
using SDBkoll.Application.Exports;
using SDBkoll.Application.Products;
using SDBkoll.Application.SafetyDataSheets;
using SDBkoll.Infrastructure;
using SDBkoll.Infrastructure.Persistence;
using SDBkoll.Web;
using SDBkoll.Web.Components;
using SDBkoll.Web.Development;
using SDBkoll.Web.Exports;

var builder = WebApplication.CreateBuilder(args);

// Blazor with interactive server rendering.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Composition root: this is the only place that connects interfaces to implementations.
// Storage: PostgreSQL, from the connection string "SDBkoll" (in Development: User Secrets).
// The database is required (decision 0009): without it the app stops at startup with a clear message.
// The app was called KemiKoll before; a connection string saved under the old name still works,
// so an existing setup keeps its database after the rename (a warning at startup says how to update it).
var connectionString = builder.Configuration.GetConnectionString("SDBkoll");
var usesOldConnectionStringName = string.IsNullOrWhiteSpace(connectionString)
    && !string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("KemiKoll"));
if (usesOldConnectionStringName)
{
    connectionString = builder.Configuration.GetConnectionString("KemiKoll");
}

builder.Services.AddInfrastructure(connectionString);

// The real system clock. Use cases ask TimeProvider for "today" so tests can use a fixed date.
builder.Services.AddSingleton(TimeProvider.System);

// Use cases: a new instance per request.
builder.Services.AddScoped<AddProduct>();
builder.Services.AddScoped<ListProducts>();
builder.Services.AddScoped<ListLocations>();
builder.Services.AddScoped<EditProduct>();
builder.Services.AddScoped<AddSafetyDataSheet>();
builder.Services.AddScoped<ManageDataSheets>();
builder.Services.AddScoped<ReadSafetyDataSheet>();
builder.Services.AddScoped<ExportInventory>();

var app = builder.Build();

if (string.IsNullOrWhiteSpace(connectionString))
{
    StartupLog.NoDatabaseConfigured(app.Logger);
    Environment.ExitCode = 1;
    return;
}

StartupLog.Storage(app.Logger, "PostgreSQL");
if (usesOldConnectionStringName)
{
    StartupLog.OldConnectionStringName(app.Logger);
}

// Check the database once at startup. If it cannot be used, stop with one clear message
// instead of failing later with a long technical error on the first page.
var database = await app.Services.CheckDatabaseAsync();
switch (database.State)
{
    case DatabaseState.Unreachable:
        StartupLog.DatabaseUnreachable(app.Logger, database.Server);
        Environment.ExitCode = 1;
        return;
    case DatabaseState.PendingMigrations:
        var missing = string.Join(", ", database.PendingMigrations);
        StartupLog.PendingMigrations(app.Logger, missing);
        Environment.ExitCode = 1;
        return;
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
else
{
    // Example products so the list is not empty during development.
    await SampleData.SeedAsync(app.Services);
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();

// Download the inventory as an Excel or PDF file. The export page (/products/export) is a form that
// sends its options here; see ExportQuery for the parameter names.
app.MapGet("/products/export.xlsx", async (ExportInventory export, [AsParameters] ExportQuery query, CancellationToken cancellationToken) =>
{
    var file = await export.ToExcelAsync(query.ToSelection(), query.ToColumns(), cancellationToken);
    return Results.File(file.Content, file.ContentType, file.FileName);
});

app.MapGet("/products/export.pdf", async (ExportInventory export, [AsParameters] ExportQuery query, CancellationToken cancellationToken) =>
{
    var file = await export.ToPdfAsync(query.ToSelection(), query.ToColumns(), cancellationToken);
    return Results.File(file.Content, file.ContentType, file.FileName);
});

// Open a stored data sheet PDF (the file link on the edit page). "inline" shows it in the browser;
// the original file name is used when the user saves it.
app.MapGet("/datasheets/{id:guid}/file", async (Guid id, ManageDataSheets dataSheets, HttpContext http, CancellationToken cancellationToken) =>
{
    var file = await dataSheets.GetFileAsync(id, cancellationToken);
    if (file is null)
    {
        return Results.NotFound();
    }

    var disposition = new ContentDispositionHeaderValue("inline");
    disposition.SetHttpFileName(file.FileName);
    http.Response.Headers.ContentDisposition = disposition.ToString();
    return Results.File(file.Content, "application/pdf");
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

await app.RunAsync();
