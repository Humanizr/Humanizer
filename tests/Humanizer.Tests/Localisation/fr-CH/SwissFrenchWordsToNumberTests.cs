namespace Humanizer.Tests.Localisation.frCH;

[UseCulture("fr-CH")]
public class SwissFrenchWordsToNumberTests
{
    [Theory]
    [InlineData("octante et un", 81)]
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