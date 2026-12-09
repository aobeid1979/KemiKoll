using System.Text.Encodings.Web;
using System.Text.Json;

using SDBkoll.Application.Documents;

namespace SDBkoll.Application.Tests.Documents;

/// <summary>
/// Regression tests on a library of sample data sheet texts (Documents/Samples).
/// </summary>
/// <remarks>
/// Each sample is two files: <c>name.txt</c> (the text of a data sheet) and
/// <c>name.expected.json</c> (what the parser must find). The samples are written for this
/// project and modelled on the layouts of real data sheets that needed a rule (month names,
/// two fields on one line, supplier under the 1.3 heading …), so they can be published.
/// Real data sheets belong to their manufacturers; test those locally in samples/private
/// (see samples/README.md).
///
/// To add a case: add <c>name.txt</c>, run the tests, check the <c>name.actual.json</c> the
/// failing test writes next to the copied sample, and save it as <c>name.expected.json</c>.
/// </remarks>
public class SafetyDataSheetSamplesTests
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, // keeps å, ä, ö readable
    };

    // The samples are copied next to the test assembly (see the .csproj).
    private static readonly string SampleFolder = Path.Combine(AppContext.BaseDirectory, "Documents", "Samples");

    public static TheoryData<string> Samples()
    {
        var names = new TheoryData<string>();
        foreach (var file in Directory.GetFiles(SampleFolder, "*.txt").Order(StringComparer.Ordinal))
        {
            names.Add(Path.GetFileNameWithoutExtension(file));
        }

        return names;
    }

    [Theory]
    [MemberData(nameof(Samples))]
    public void Sample_GivesTheExpectedResult(string name)
    {
        var text = File.ReadAllText(Path.Combine(SampleFolder, name + ".txt"));

        var actual = JsonSerializer.Serialize(SafetyDataSheetTextParser.Parse(text), JsonOptions);

        var expectedFile = Path.Combine(SampleFolder, name + ".expected.json");
        if (!File.Exists(expectedFile))
        {
            var actualFile = Path.Combine(SampleFolder, name + ".actual.json");
            File.WriteAllText(actualFile, actual + "\n");
            Assert.Fail($"No expected result for sample '{name}'. Check {actualFile} and save it as Documents/Samples/{name}.expected.json.");
        }

        Assert.Equal(Normalize(File.ReadAllText(expectedFile)), Normalize(actual));
    }

    [Fact]
    public void Library_HasSamples() => Assert.True(Samples().Count >= 5, "The sample library should not be empty.");

    // Line endings and a final newline do not matter.
    private static string Normalize(string json) => json.Replace("\r\n", "\n", StringComparison.Ordinal).Trim();
}
