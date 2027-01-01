namespace Humanizer.Tests.Localisation.el;

[UseCulture("el")]
public class GreekWordsToNumberTests
{
    [Theory]
    [InlineData("μηδέν", 0)]
    [InlineData("δεκαπέντε", 15)]
    [InlineData("τέσσερις χιλιάδες", 4000)]
    [InlineData("μείον ένα", -1)]
    [InlineData("δύο τετράκις εκατομμύρια", 2_000_000_000_000_000)]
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