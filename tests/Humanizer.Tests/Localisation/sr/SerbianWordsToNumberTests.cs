namespace Humanizer.Tests.Localisation.sr;

[UseCulture("sr")]
public class SerbianWordsToNumberTests
{
    [Theory]
    [InlineData("- пет", -5)]
    [InlineData("минус пет", -5)]
    [InlineData("петдесет", 50)]
    [InlineData("педесет", 50)]
    [InlineData("шездесет", 60)]
    [InlineData("деведесет", 90)]
    [InlineData("две хиљаде", 2000)]
    [InlineData("пет милијарди", 5000000000)]
    public void ToNumber(string words, long expected) =>
        Assert.Equal(expected, words.ToNumber(CultureInfo.CurrentCulture));

    [Fact]
    public void ToNumberReadsWhatToWordsWrites()
    {
        for (var number = -999; number < 10_000; number++)
        {
            Assert.Equal(number, number.ToWords().ToNumber(CultureInfo.CurrentCulture));
        }
    }
}