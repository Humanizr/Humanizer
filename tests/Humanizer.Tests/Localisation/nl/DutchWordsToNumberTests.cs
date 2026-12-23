namespace Humanizer.Tests.Localisation.nl;

[UseCulture("nl")]
public class DutchWordsToNumberTests
{
    [Theory]
    [InlineData("eenentwintig", 21)]
    [InlineData("tweeëntwintig", 22)]
    [InlineData("tweeentwintig", 22)]
    [InlineData("drieëntwintig", 23)]
    [InlineData("vierentwintig", 24)]
    [InlineData("tweeëndertig", 32)]
    [InlineData("drieënnegentig", 93)]
    [InlineData("honderdtweeëntwintig", 122)]
    [InlineData("min drieëntachtig", -83)]
    [InlineData("tweeëntwintigste", 22)]
    public void ToNumber(string words, long expected) =>
        Assert.Equal(expected, words.ToNumber(CultureInfo.CurrentCulture));

    [Fact]
    public void ToNumberReadsEveryCompoundThatToWordsWrites()
    {
        for (var number = 0; number < 1000; number++)
        {
            Assert.Equal(number, number.ToWords().ToNumber(CultureInfo.CurrentCulture));
        }
    }
}