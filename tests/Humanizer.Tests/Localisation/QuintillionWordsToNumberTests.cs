namespace Humanizer.Tests.Localisation;

public class QuintillionWordsToNumberTests
{
    [Theory]
    [InlineData("et", "triljon")]
    [InlineData("mk", "еден трилион")]
    [InlineData("sq", "një trilion")]
    public void ToNumberReadsQuintillions(string cultureName, string words)
    {
        var culture = new CultureInfo(cultureName);

        Assert.Equal(1_000_000_000_000_000_000, words.ToNumber(culture));
        foreach (var number in new[] { 2_000_000_000_000_000_000, 5_004_003_002_001_021, long.MaxValue })
        {
            Assert.Equal(number, number.ToWords(culture).ToNumber(culture));
            Assert.Equal(-number, (-number).ToWords(culture).ToNumber(culture));
        }

        Assert.False($"{10.ToWords(culture)} {2_000_000_000_000_000_000.ToWords(culture).Split(' ')[1]}".TryToNumber(out _, culture));
    }
}