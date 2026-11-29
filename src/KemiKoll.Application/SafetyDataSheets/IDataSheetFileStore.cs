namespace KemiKoll.Application.SafetyDataSheets;

/// <summary>
/// Stores the PDF files of safety data sheets, so the original can be opened later.
/// </summary>
/// <remarks>
/// One file per data sheet, found by the data sheet's id. The facts about the data sheet
/// (revision date, language, file name) stay in <see cref="ISafetyDataSheetRepository"/>;
/// this store only holds the bytes, so listing data sheets never loads files.
/// See decision 0008 for why the files are kept in the database.
/// </remarks>
public interface IDataSheetFileStore
{
    /// <summary>Saves the PDF of a data sheet, replacing any earlier file for it.</summary>
    /// <param name="sheetId">The id of the data sheet the file belongs to.</param>
    /// <param name="content">The PDF file. Check it first with <see cref="DataSheetFileRules.Check"/>.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>A task that completes when the file is saved.</returns>
    Task SaveAsync(Guid sheetId, byte[] content, CancellationToken cancellationToken = default);

    /// <summary>Loads the PDF of a data sheet.</summary>
    /// <param name="sheetId">The id of the data sheet.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The file, or <see langword="null"/> when no file was stored (data sheets added before files were kept).</returns>
    Task<byte[]?> GetAsync(Guid sheetId, CancellationToken cancellationToken = default);

    /// <summary>Tells which of the given data sheets have a stored file.</summary>
    /// <param name="sheetIds">The data sheets to check.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The ids that have a file.</returns>
    Task<IReadOnlySet<Guid>> WhichHaveFilesAsync(IReadOnlyCollection<Guid> sheetIds, CancellationToken cancellationToken = default);

    /// <summary>Deletes the PDF of a data sheet, if there is one.</summary>
    /// <param name="sheetId">The id of the data sheet.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>A task that completes when the file is deleted.</returns>
    Task DeleteAsync(Guid sheetId, CancellationToken cancellationToken = default);
}
