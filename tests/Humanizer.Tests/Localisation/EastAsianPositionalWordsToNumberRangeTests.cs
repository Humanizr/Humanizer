namespace Humanizer.Tests.Localisation;

public class EastAsianPositionalWordsToNumberRangeTests
{
    [Theory]
    [InlineData("ja", "千京")]
    [InlineData("ko", "천경")]
    [InlineData("th", "สิบล้านล้านล้าน")]
    [InlineData("zh-CN", "一千京")]
    [InlineData("zh-Hans", "负一千京")]
    [InlineData("zh-Hant", "一千京")]
    public void TryToNumberRejectsValuesOutsideTheLongRange(string cultureName, string words)
    {
        var culture = new CultureInfo(cultureName);

        Assert.False(words.TryToNumber(out var number, culture, out var unrecognizedWord));
        Assert.Equal(0, number);
        Assert.NotNull(unrecognizedWord);
        Assert.Throws<ArgumentException>(() => words.ToNumber(culture));
    }

    [Theory]
    [InlineData("ja")]
    [InlineData("ko")]
    [InlineData("th")]
    [InlineData("zh-Hans")]
    [InlineData("zh-Hant")]
    public void ToNumberReadsTheLimitsOfLong(string cultureName)
    {
        var culture = new CultureInfo(cultureName);

        Assert.Equal(long.MaxValue, long.MaxValue.ToWords(culture).ToNumber(culture));
        Assert.Equal(long.MinValue, long.MinValue.ToWords(culture).ToNumber(culture));
    }
}