using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;

namespace SDBkoll.Infrastructure.Persistence;

/// <summary>
/// Creates a <see cref="SDBkollDbContext"/> for the <c>dotnet ef</c> command-line tool
/// (creating migrations, updating the database). Not used when the app runs.
/// </summary>
/// <remarks>
/// <para>
/// <c>dotnet ef migrations add</c> does not connect to a database, so the default
/// connection string below is never used for it.
/// </para>
/// <para>
/// <c>dotnet ef database update</c> does connect. Pass the real connection string with
/// <c>--connection</c>, so the password stays out of the code:
/// <code>dotnet ef database update --project src/SDBkoll.Infrastructure --connection "Host=localhost;Port=5432;Database=kemikoll;Username=kemikoll;Password=..."</code>
/// </para>
/// </remarks>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<SDBkollDbContext>
{
    // No password: only good enough for commands that do not connect.
    private const string DefaultConnectionString = "Host=localhost;Port=5432;Database=kemikoll;Username=kemikoll";

    /// <inheritdoc />
    public SDBkollDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<SDBkollDbContext>()
            .UseNpgsql(DefaultConnectionString)
            .Options;

        return new SDBkollDbContext(options);
    }
}
