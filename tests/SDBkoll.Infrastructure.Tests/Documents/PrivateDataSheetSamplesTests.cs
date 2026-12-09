using System.Text.Encodings.Web;
using System.Text.Json;

using SDBkoll.Application.Documents;
using SDBkoll.Infrastructure.Documents;

namespace SDBkoll.Infrastructure.Tests.Documents;

/// <summary>
/// Reads the real data sheet PDFs in <c>samples/private</c>, if there are any, the same way the
/// app does (PdfPig + the rules), and compares with each PDF's <c>.expected.json</c>.
/// </summary>
/// <remarks>
/// The folder is ignored by Git: real data sheets belong to their manufacturers and are not
/// published. On a computer (or in CI) without the folder, this test has nothing to check and passes.
/// For a PDF without an expected result, the test writes <c>name.actual.json</c> next to it and fails:
/// check that file and rename it to <c>name.expected.json</c>. See samples/README.md.
/// </remarks>
public class PrivateDataSheetSamplesTests
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    [Fact]
    public async Task EveryPrivatePdf_GivesItsExpectedResult()
    {
        var folder = PrivateSampleFolder();
        if (folder is null)
        {
            return; // No private samples on this computer.
        }

        var reader = new ReadSafetyDataSheet(new PdfPigTextReader());
        var problems = new List<string>();

        foreach (var pdf in Directory.GetFiles(folder, "*.pdf").Order(StringComparer.Ordinal))
        {
            var name = Path.GetFileNameWithoutExtension(pdf);
            await using var stream = File.OpenRead(pdf);
            var result = await reader.ExecuteAsync(stream);
            var actual = result.Succeeded
                ? JsonSerializer.Serialize(result.Extraction, JsonOptions)
                : JsonSerializer.Serialize(new { error = result.Error }, JsonOptions);

            var expectedFile = Path.Combine(folder, name + ".expected.json");
            var actualFile = Path.Combine(folder, name + ".actual.json");
            if (!File.Exists(expectedFile))
            {
                await File.WriteAllTextAsync(actualFile, actual + "\n");
                problems.Add($"{name}: no expected result yet. Check {name}.actual.json and rename it to {name}.expected.json.");
            }
            else if (Normalize(await File.ReadAllTextAsync(expectedFile)) != Normalize(actual))
            {
                await File.WriteAllTextAsync(actualFile, actual + "\n");
                problems.Add($"{name}: the result changed. Compare {name}.expected.json with {name}.actual.json.");
            }
            else
            {
                File.Delete(actualFile); // left over from an earlier failure
            }
        }

        Assert.True(problems.Count == 0, string.Join(Environment.NewLine, problems));
    }

    // samples/private in the repository root (the folder with SDBkoll.slnx), or null when it does not exist.
    private static string? PrivateSampleFolder()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "SDBkoll.slnx")))
            {
                var folder = Path.Combine(directory.FullName, "samples", "private");
                return Directory.Exists(folder) ? folder : null;
            }
        }

        return null;
    }

    private static string Normalize(string json) => json.Replace("\r\n", "\n", StringComparison.Ordinal).Trim();
}
