namespace Humanizer.Tests.Localisation.zh_Hant;

[UseCulture("zh-Hant")]
public class TraditionalChineseOrdinalWordsTests
{
    [Theory]
    [InlineData(1, "第一")]
    [InlineData(21, "第二十一")]
    [InlineData(10_000, "第一萬")]
    public void ToOrdinalWordsPutsNoSpaceAfterThePrefix(int number, string expected)
    {
        Assert.Equal(expected, number.ToOrdinalWords());
        Assert.Equal(number, expected.ToNumber(CultureInfo.CurrentCulture));
    }

    [Fact]
    public void ToNumberStillReadsASpaceAfterThePrefix() =>
        Assert.Equal(21, "第 二十一".ToNumber(CultureInfo.CurrentCulture));
}