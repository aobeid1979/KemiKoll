using KemiKoll.Application.SafetyDataSheets;

namespace KemiKoll.Application.Tests.TestDoubles;

/// <summary>A minimal file store for tests: a dictionary from data sheet id to bytes.</summary>
internal sealed class FakeDataSheetFileStore : IDataSheetFileStore
{
    public Dictionary<Guid, byte[]> Files { get; } = [];

    /// <summary>A tiny valid "PDF" for tests: just the header the rules check.</summary>
    public static byte[] SamplePdf { get; } = "%PDF-1.7 test"u8.ToArray();

    public Task SaveAsync(Guid sheetId, byte[] content, CancellationToken cancellationToken = default)
    {
        Files[sheetId] = content;
        return Task.CompletedTask;
    }

    public Task<byte[]?> GetAsync(Guid sheetId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Files.GetValueOrDefault(sheetId));

    public Task<IReadOnlySet<Guid>> WhichHaveFilesAsync(IReadOnlyCollection<Guid> sheetIds, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlySet<Guid>>(sheetIds.Where(Files.ContainsKey).ToHashSet());

    public Task DeleteAsync(Guid sheetId, CancellationToken cancellationToken = default)
    {
        Files.Remove(sheetId);
        return Task.CompletedTask;
    }
}
