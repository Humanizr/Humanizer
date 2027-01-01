namespace Humanizer.Tests.Localisation.hy;

[UseCulture("hy")]
public class ArmenianWordsToNumberTests
{
    [Theory]
    [InlineData("քսաներկու", 22)]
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