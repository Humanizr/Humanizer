namespace Humanizer.Tests.Localisation;

public class WordsToNumberRangeTests
{
    [Theory]
    [InlineData("fr", "dix trillions")]
    [InlineData("fr", "moins dix trillions")]
    [InlineData("fr-BE", "dix trillions")]
    [InlineData("fr-CH", "dix trillions")]
    [InlineData("fil", "sampung kwintilyon")]
    [InlineData("id", "sepuluh kuintiliun")]
    [InlineData("ms", "sepuluh kuintilion")]
    public void TryToNumberRejectsValuesOutsideTheLongRange(string cultureName, string words)
    {
        var culture = new CultureInfo(cultureName);

        Assert.False(words.TryToNumber(out var number, culture, out var unrecognizedWord));
        Assert.Equal(0, number);
        Assert.NotNull(unrecognizedWord);
        Assert.Throws<ArgumentException>(() => words.ToNumber(culture));
    }

    [Theory]
    [InlineData("fr")]
    [InlineData("fil")]
    public void ToNumberReadsTheLimitsOfLong(string cultureName)
    {
        var culture = new CultureInfo(cultureName);

        var minValue = long.MinValue.ToWords(culture);

        Assert.Equal(long.MaxValue, long.MaxValue.ToWords(culture).ToNumber(culture));
        Assert.Equal(long.MinValue, minValue.ToNumber(culture));
        Assert.False(minValue[(minValue.IndexOf(' ') + 1)..].TryToNumber(out _, culture));
    }
}