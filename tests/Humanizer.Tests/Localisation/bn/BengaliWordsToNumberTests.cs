namespace Humanizer.Tests.Localisation.bn;

[UseCulture("bn")]
public class BengaliWordsToNumberTests
{
    [Theory]
    [InlineData("তেরো", 13)]
    [InlineData("উননব্বই", 89)]
    [InlineData("নিরানব্বই", 99)]
    [InlineData("একশ উননব্বই", 189)]
    [InlineData("নয়শ", 900)]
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