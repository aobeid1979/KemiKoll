using System.Collections.Frozen;

namespace KemiKoll.Infrastructure.Exports;

/// <summary>
/// The nine GHS pictograms as PNG images, for the PDF export.
/// </summary>
/// <remarks>
/// PDFsharp cannot draw SVG, so the SVGs of the web app (wwwroot/img/ghs, from Wikimedia Commons,
/// see THIRD-PARTY-NOTICES) were converted once to 160 × 160 PNG with a white background:
/// <code>rsvg-convert -w 160 -h 160 -b white -f png -o GHS02.png GHS02.svg</code>
/// The PNGs are built into the assembly (see KemiKoll.Infrastructure.csproj).
/// </remarks>
internal static class PictogramImages
{
    // Loaded once: code ("GHS02") → MigraDoc image name ("base64:iVBOR…").
    private static readonly FrozenDictionary<string, string> ByCode = Load();

    /// <summary>
    /// The image for a pictogram code, as a name MigraDoc's AddImage understands,
    /// or <see langword="null"/> for an unknown code (the PDF then shows the code as text).
    /// </summary>
    /// <param name="code">The pictogram code, for example "GHS02".</param>
    /// <returns>The image name, or <see langword="null"/>.</returns>
    public static string? ImageName(string code) => ByCode.GetValueOrDefault(code);

    private static FrozenDictionary<string, string> Load()
    {
        var assembly = typeof(PictogramImages).Assembly;
        var images = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        for (var number = 1; number <= 9; number++)
        {
            var code = $"GHS0{number}";
            using var stream = assembly.GetManifestResourceStream($"KemiKoll.Pictograms.{code}.png")
                ?? throw new InvalidOperationException($"The pictogram resource {code}.png is missing.");
            using var memory = new MemoryStream();
            stream.CopyTo(memory);
            images[code] = "base64:" + Convert.ToBase64String(memory.ToArray());
        }

        return images.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
    }
}
