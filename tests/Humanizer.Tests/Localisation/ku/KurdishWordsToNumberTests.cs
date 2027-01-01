namespace Humanizer.Tests.Localisation.ku;

[UseCulture("ku")]
public class KurdishWordsToNumberTests
{
    [Theory]
    [InlineData("سێزدە", 13)]
    public void ToNumber(string words, long expected) =>
        Assert.Equal(expected, words.ToNumber(CultureInfo.CurrentCulture));

    [Fact]
    public void ToNumberReadsWhatToWordsWrites()
    {
        for (var number = 0; number < 10_000; number++)
        {
            Assert.Equal(number, number.ToWords().ToNumber(CultureInfo.CurrentCulture));
        }
    }
}