namespace Humanizer.Tests.Localisation.fil;

[UseCulture("fil")]
public class FilipinoWordsToNumberTests
{
    [Theory]
    [InlineData("apat na daan", 400)]
    public void ToNumber(string words, long expected) =>
        Assert.Equal(expected, words.ToNumber(CultureInfo.CurrentCulture));

    [Theory]
    [InlineData("na")]
    [InlineData("at")]
    [InlineData("minus na")]
    public void ToNumberRejectsALinkerWithoutANumber(string words) =>
        Assert.False(words.TryToNumber(out _, CultureInfo.CurrentCulture));

    [Fact]
    public void ToNumberReadsWhatToWordsWrites()
    {
        for (var number = 0; number < 10_000; number++)
        {
            Assert.Equal(number, number.ToWords().ToNumber(CultureInfo.CurrentCulture));
        }
    }
}