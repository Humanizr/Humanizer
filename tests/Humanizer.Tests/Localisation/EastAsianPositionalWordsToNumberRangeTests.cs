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
    [InlineData("ja", "九百二十二京三千三百七十二兆三百六十八億五千四百七十七万五千八百八")]
    [InlineData("ja", "マイナス 九百二十二京三千三百七十二兆三百六十八億五千四百七十七万五千八百九")]
    [InlineData("ko", "구백이십이경삼천삼백칠십이조삼백육십팔억오천사백칠십칠만오천팔백팔")]
    [InlineData("ko", "마이너스 구백이십이경삼천삼백칠십이조삼백육십팔억오천사백칠십칠만오천팔백구")]
    [InlineData("zh-Hans", "九百二十二京三千三百七十二兆零三百六十八亿五千四百七十七万五千八百零八")]
    [InlineData("zh-Hans", "负九百二十二京三千三百七十二兆零三百六十八亿五千四百七十七万五千八百零九")]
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