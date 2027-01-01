namespace Humanizer.Tests.Localisation.frBE;

[UseCulture("fr-BE")]
public class BelgianFrenchWordsToNumberTests
{
    [Theory]
    [InlineData("nonante-neuf", 99)]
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