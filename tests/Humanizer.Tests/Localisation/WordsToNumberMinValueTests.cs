namespace Humanizer.Tests.Localisation;

public class WordsToNumberMinValueTests
{
    [Theory]
    [InlineData("da", "minus ")]
    [InlineData("de", "minus ")]
    [InlineData("hu", "mínusz ")]
    [InlineData("lb", "minus ")]
    [InlineData("nl", "min ")]
    [InlineData("so", "laga jaray ")]
    public void ToNumberReadsTheLimitsOfLong(string cultureName, string negativePrefix)
    {
        var culture = new CultureInfo(cultureName);
        var minValue = long.MinValue.ToWords(culture);

        Assert.Equal(long.MaxValue, long.MaxValue.ToWords(culture).ToNumber(culture));
        Assert.Equal(long.MinValue, minValue.ToNumber(culture));
        Assert.StartsWith(negativePrefix, minValue);
        Assert.False(minValue[negativePrefix.Length..].TryToNumber(out _, culture));
    }
}