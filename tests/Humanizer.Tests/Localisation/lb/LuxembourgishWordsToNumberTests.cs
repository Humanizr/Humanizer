namespace Humanizer.Tests.Localisation.lb;

[UseCulture("lb")]
public class LuxembourgishWordsToNumberTests
{
    [Theory]
    [InlineData("siechzéng", 16)]
    [InlineData("eenavéierzeg", 41)]
    [InlineData("eenanzwanzeg", 21)]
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