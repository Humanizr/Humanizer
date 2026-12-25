namespace Humanizer.Tests.Localisation;

public class WordsToNumberMinValueTests
{
    [Theory]
    [InlineData("da")]
    [InlineData("de")]
    [InlineData("hu")]
    [InlineData("lb")]
    [InlineData("nl")]
    [InlineData("so")]
    public void ToNumberReadsTheLimitsOfLong(string cultureName)
    {
        var culture = new CultureInfo(cultureName);
        var minValue = long.MinValue.ToWords(culture);

        Assert.Equal(long.MaxValue, long.MaxValue.ToWords(culture).ToNumber(culture));
        Assert.Equal(long.MinValue, minValue.ToNumber(culture));
        Assert.False(minValue[(minValue.IndexOf(' ') + 1)..].TryToNumber(out _, culture));
    }
}