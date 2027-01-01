namespace Humanizer.Tests.Localisation.zuZA;

[UseCulture("zu-ZA")]
public class ZuluWordsToNumberTests
{
    [Theory]
    [InlineData("amashumi amabili kubili", 22)]
    [InlineData("kanye ikhulu na ishumi nanye", 111)]
    [InlineData("kanye ikhulu na amashumi ayisishiyagalolunye", 190)]
    public void ToNumber(string words, long expected) =>
        Assert.Equal(expected, words.ToNumber(CultureInfo.CurrentCulture));

    [Theory]
    [InlineData("amashumi")]
    [InlineData("amashumi kubili")]
    public void ToNumberRejectsAnIncompleteTensPhrase(string words) =>
        Assert.False(words.TryToNumber(out _, CultureInfo.CurrentCulture));

    [Fact]
    public void ToNumberReadsWhatToWordsWrites()
    {
        for (var number = 0; number < 10_000; number++)
        {
            Assert.Equal(number, number.ToWords().ToNumber(CultureInfo.CurrentCulture));
        }

        for (var count = 1L; count < 1000; count++)
        {
            Assert.Equal(count * 1000, (count * 1000).ToWords().ToNumber(CultureInfo.CurrentCulture));
            Assert.Equal(count * 1_000_000, (count * 1_000_000).ToWords().ToNumber(CultureInfo.CurrentCulture));
        }
    }
}