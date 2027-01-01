namespace Humanizer.Tests.Localisation.ar;

[UseCulture("ar")]
public class ArabicWordsToNumberTests
{
    [Theory]
    [InlineData("مئتان", 200)]
    [InlineData("ألفان", 2000)]
    [InlineData("تريليونان", 2_000_000_000_000)]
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

    [Theory]
    [InlineData("إحدى عشرة", 11)]
    [InlineData("احدى عشرة", 11)]
    public void ToNumberReadsFeminineEleven(string words, long expected) =>
        Assert.Equal(expected, words.ToNumber(CultureInfo.CurrentCulture));

    [Fact]
    public void ToNumberReadsTheFeminineWordsToWordsWrites()
    {
        for (var number = 0; number < 2_000; number++)
        {
            Assert.Equal(number, number.ToWords(GrammaticalGender.Feminine).ToNumber(CultureInfo.CurrentCulture));
        }
    }
}