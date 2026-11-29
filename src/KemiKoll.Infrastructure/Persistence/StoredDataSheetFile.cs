namespace KemiKoll.Infrastructure.Persistence;

/// <summary>
/// One stored PDF file of a safety data sheet: a row in table <c>safety_data_sheet_files</c>.
/// </summary>
/// <remarks>
/// Not a domain class: the file bytes are a storage detail. Kept in its own table, so loading
/// data sheets (for lists and status) never loads files. See decision 0008.
/// </remarks>
public sealed class StoredDataSheetFile
{
    /// <summary>The data sheet this file belongs to; also the key (one file per data sheet).</summary>
    public Guid SheetId { get; set; }

    /// <summary>The PDF file.</summary>
    public byte[] Content { get; set; } = [];

    /// <summary>Size of <see cref="Content"/> in bytes, stored so it can be shown without loading the file.</summary>
    public int SizeBytes { get; set; }

    /// <summary>When the file was stored (UTC).</summary>
    public DateTimeOffset StoredAt { get; set; }
}
