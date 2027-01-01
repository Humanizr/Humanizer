namespace Humanizer.Tests.Localisation.cs;

[UseCulture("cs")]
public class CzechWordsToNumberTests
{
    [Theory]
    [InlineData("dvě stě", 200)]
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