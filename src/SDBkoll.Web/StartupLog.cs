namespace SDBkoll.Web;

/// <summary>
/// Log messages written while the app starts.
/// </summary>
/// <remarks>
/// [LoggerMessage] lets the compiler generate the logging code, which is faster than
/// calling LogInformation directly (analyzer rule CA1848).
/// </remarks>
internal static partial class StartupLog
{
    /// <summary>Logs which storage the app uses: PostgreSQL or in memory.</summary>
    /// <param name="logger">The logger to write to.</param>
    /// <param name="storage">A short description of the storage.</param>
    [LoggerMessage(Level = LogLevel.Information, Message = "Storage: {Storage}")]
    public static partial void Storage(ILogger logger, string storage);

    /// <summary>Logs that no database is configured, with the command that configures it.</summary>
    /// <param name="logger">The logger to write to.</param>
    [LoggerMessage(
        Level = LogLevel.Critical,
        Message = "No database is configured. SDBkoll needs PostgreSQL: start it with \"docker compose up -d\", then run: dotnet user-secrets set \"ConnectionStrings:SDBkoll\" \"Host=localhost;Port=5432;Database=kemikoll;Username=kemikoll;Password=<your password>\" --project src/SDBkoll.Web (see README, \"Local database\")")]
    public static partial void NoDatabaseConfigured(ILogger logger);

    /// <summary>Logs that the connection string still has the app's old name (KemiKoll), with the fix.</summary>
    /// <param name="logger">The logger to write to.</param>
    [LoggerMessage(
        Level = LogLevel.Warning,
        Message = "The connection string is saved as \"ConnectionStrings:KemiKoll\" (the app's old name). It still works; to update it, run: dotnet user-secrets set \"ConnectionStrings:SDBkoll\" \"<your connection string>\" --project src/SDBkoll.Web")]
    public static partial void OldConnectionStringName(ILogger logger);

    /// <summary>Logs that the database server cannot be reached, with the fix.</summary>
    /// <param name="logger">The logger to write to.</param>
    /// <param name="server">"host:port" of the database server.</param>
    [LoggerMessage(
        Level = LogLevel.Critical,
        Message = "Cannot reach the PostgreSQL database at {Server}. Is Docker running? Start it with: docker compose up -d")]
    public static partial void DatabaseUnreachable(ILogger logger, string server);

    /// <summary>Logs that the database is missing migrations, with the fix.</summary>
    /// <param name="logger">The logger to write to.</param>
    /// <param name="migrations">The names of the missing migrations.</param>
    [LoggerMessage(
        Level = LogLevel.Critical,
        Message = "The database is missing these migrations: {Migrations}. Update it with: dotnet ef database update --project src/SDBkoll.Infrastructure --connection \"<your connection string>\"")]
    public static partial void PendingMigrations(ILogger logger, string migrations);
}
