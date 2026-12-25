namespace Humanizer.Tests.Localisation.zh_Hant;

[UseCulture("zh-Hant")]
public class TraditionalChineseWordsToNumberTests
{
    [Theory]
    [InlineData("一萬", 10_000)]
    [InlineData("負三萬五千", -35_000)]
    [InlineData("十二億零三百四十五萬", 1_203_450_000)]
    [InlineData("一万", 10_000)]
    [InlineData("负十二亿", -1_200_000_000)]
    public void ToNumber(string words, long expected) =>
        Assert.Equal(expected, words.ToNumber(CultureInfo.CurrentCulture));
}
