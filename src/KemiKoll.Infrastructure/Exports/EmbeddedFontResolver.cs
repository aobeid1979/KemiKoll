using PdfSharp.Fonts;

namespace KemiKoll.Infrastructure.Exports;

/// <summary>
/// Gives PDFsharp the Noto Sans font that is built into this assembly.
/// </summary>
/// <remarks>
/// PDFsharp needs the font file itself to measure and embed text. Windows fonts are not
/// available on Linux servers (or in CI), so the app carries its own font: Noto Sans
/// (SIL Open Font License, see Fonts/OFL.txt), which has å, ä, ö and the rest of Europe.
/// Every font name asked for is answered with Noto Sans, regular or bold.
/// </remarks>
internal sealed class EmbeddedFontResolver : IFontResolver
{
    /// <summary>The font family name used in the PDF documents.</summary>
    public const string FamilyName = "Noto Sans";

    private const string RegularFace = "NotoSans-Regular";
    private const string BoldFace = "NotoSans-Bold";

    private static readonly Lock Gate = new();

    /// <summary>
    /// Makes this the font resolver of PDFsharp. PDFsharp has one global setting, so this
    /// is done once, before the first PDF is written.
    /// </summary>
    public static void Register()
    {
        lock (Gate)
        {
            if (GlobalFontSettings.FontResolver is not EmbeddedFontResolver)
            {
                GlobalFontSettings.FontResolver = new EmbeddedFontResolver();
            }
        }
    }

    /// <inheritdoc/>
    public FontResolverInfo ResolveTypeface(string familyName, bool bold, bool italic) =>
        // There is no italic file; PDFsharp slants the regular one when italic is asked for.
        new(bold ? BoldFace : RegularFace, mustSimulateBold: false, mustSimulateItalic: italic);

    /// <inheritdoc/>
    public byte[] GetFont(string faceName)
    {
        // The files are embedded resources named in KemiKoll.Infrastructure.csproj.
        var resourceName = $"KemiKoll.Fonts.{faceName}.ttf";
        using var stream = typeof(EmbeddedFontResolver).Assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"The font resource '{resourceName}' is missing.");
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }
}
