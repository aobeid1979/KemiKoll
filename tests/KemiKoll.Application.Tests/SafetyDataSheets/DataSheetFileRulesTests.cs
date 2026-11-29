using KemiKoll.Application.SafetyDataSheets;

namespace KemiKoll.Application.Tests.SafetyDataSheets;

public class DataSheetFileRulesTests
{
    [Fact]
    public void Check_Pdf_IsFine() => Assert.Null(DataSheetFileRules.Check("%PDF-1.4\n…"u8.ToArray()));

    [Fact]
    public void Check_Empty() => Assert.Equal("The data sheet file is empty.", DataSheetFileRules.Check([]));

    [Fact]
    public void Check_NotAPdf() =>
        Assert.Equal("The data sheet file is not a PDF.", DataSheetFileRules.Check("PK\u0003\u0004 a Word file"u8.ToArray()));

    [Fact]
    public void Check_TooLarge()
    {
        var content = new byte[DataSheetFileRules.MaxBytes + 1];
        "%PDF-"u8.CopyTo(content);

        Assert.Equal("The data sheet file is larger than 20 MB.", DataSheetFileRules.Check(content));
    }
}
