namespace Humanizer.Tests.Localisation.eu;

[UseCulture("eu")]
public class BasqueWordsToNumberTests
{
    [Theory]
    [InlineData("milioi bat", 1_000_000)]
    [InlineData("milioi bat eta bat", 1_000_001)]
    [InlineData("bi milioi eta bat", 2_000_001)]
    [InlineData("minus bi milioi eta bat", -2_000_001)]
    [InlineData("bi milioi eta bi", 2_000_002)]
    [InlineData("mila milioi", 1_000_000_000)]
    [InlineData("bi bilioi eta bat", 2_000_000_000_001)]
    [InlineData("bi trilioi eta bat", 2_000_000_000_000_000_001)]
    public void ToNumber(string words, long expected) =>
        Assert.Equal(expected, words.ToNumber(CultureInfo.CurrentCulture));

    [Fact]
    public void ToNumberReadsAMillionCountFollowedByOne()
    {
        for (var count = 1L; count < 1000; count++)
        {
            var number = count * 1_000_000 + 1;
            Assert.Equal(number, number.ToWords().ToNumber(CultureInfo.CurrentCulture));
        }
    }
}