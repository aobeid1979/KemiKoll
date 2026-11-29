using System.Collections.Concurrent;

using KemiKoll.Application.SafetyDataSheets;

namespace KemiKoll.Infrastructure.SafetyDataSheets;

/// <summary>
/// Keeps data sheet PDF files in memory, when no database is configured.
/// </summary>
/// <remarks>All files are lost when the application stops. Register it as a singleton; it is thread-safe.</remarks>
public sealed class InMemoryDataSheetFileStore : IDataSheetFileStore
{
    private readonly ConcurrentDictionary<Guid, byte[]> _files = new();

    /// <inheritdoc />
    public Task SaveAsync(Guid sheetId, byte[] content, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);
        _files[sheetId] = content;
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<byte[]?> GetAsync(Guid sheetId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_files.GetValueOrDefault(sheetId));

    /// <inheritdoc />
    public Task<IReadOnlySet<Guid>> WhichHaveFilesAsync(IReadOnlyCollection<Guid> sheetIds, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sheetIds);
        return Task.FromResult<IReadOnlySet<Guid>>(sheetIds.Where(_files.ContainsKey).ToHashSet());
    }

    /// <inheritdoc />
    public Task DeleteAsync(Guid sheetId, CancellationToken cancellationToken = default)
    {
        _files.TryRemove(sheetId, out _);
        return Task.CompletedTask;
    }
}
