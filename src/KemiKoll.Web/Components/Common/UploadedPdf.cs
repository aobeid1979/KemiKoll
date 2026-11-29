using KemiKoll.Application.SafetyDataSheets;

using Microsoft.AspNetCore.Components.Forms;

namespace KemiKoll.Web.Components.Common;

/// <summary>
/// Reads an uploaded data sheet PDF into memory once, so it can be both read for suggestions
/// and stored when the user saves.
/// </summary>
internal static class UploadedPdf
{
    /// <summary>The upload limit, the same as for stored files: 20 MB.</summary>
    public const long MaxBytes = DataSheetFileRules.MaxBytes;

    /// <summary>Reads the whole file.</summary>
    /// <param name="file">The file chosen by the user.</param>
    /// <returns>The file contents.</returns>
    /// <exception cref="IOException">The file is larger than <see cref="MaxBytes"/>.</exception>
    public static async Task<byte[]> ReadAsync(IBrowserFile file)
    {
        await using var stream = file.OpenReadStream(MaxBytes);
        using var memory = new MemoryStream();
        await stream.CopyToAsync(memory);
        return memory.ToArray();
    }
}
