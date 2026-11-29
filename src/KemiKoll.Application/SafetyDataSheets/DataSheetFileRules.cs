namespace KemiKoll.Application.SafetyDataSheets;

/// <summary>
/// The rules for a data sheet file that is going to be stored.
/// </summary>
public static class DataSheetFileRules
{
    /// <summary>The largest file that is stored: 20 MB, the same limit as for reading uploads.</summary>
    public const int MaxBytes = 20 * 1024 * 1024;

    /// <summary>Checks that the file is a PDF and not too large.</summary>
    /// <param name="content">The file.</param>
    /// <returns>A message for the user, or <see langword="null"/> when the file is fine.</returns>
    public static string? Check(byte[] content)
    {
        ArgumentNullException.ThrowIfNull(content);

        if (content.Length == 0)
        {
            return "The data sheet file is empty.";
        }

        if (content.Length > MaxBytes)
        {
            return "The data sheet file is larger than 20 MB.";
        }

        // Every PDF file starts with "%PDF-" (bytes 25 50 44 46 2D).
        return content.AsSpan().StartsWith("%PDF-"u8) ? null : "The data sheet file is not a PDF.";
    }
}
