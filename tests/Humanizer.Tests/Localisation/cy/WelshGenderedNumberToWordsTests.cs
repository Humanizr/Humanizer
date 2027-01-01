namespace Humanizer.Tests.Localisation.cy;

[UseCulture("cy")]
public class WelshGenderedNumberToWordsTests
{
    [Theory]
    [InlineData(2, GrammaticalGender.Feminine, "dwy")]
    [InlineData(3, GrammaticalGender.Feminine, "tair")]
    [InlineData(4, GrammaticalGender.Feminine, "pedair")]
    [InlineData(2, GrammaticalGender.Masculine, "dau")]
    [InlineData(5, GrammaticalGender.Feminine, "pump")]
    [InlineData(20, GrammaticalGender.Feminine, "dau ddeg")]
    [InlineData(22, GrammaticalGender.Feminine, "dau ddeg dwy")]
    [InlineData(102, GrammaticalGender.Feminine, "cant a dwy")]
    [InlineData(-3, GrammaticalGender.Feminine, "minws tair")]
    public void ToWordsUsesTheGender(long number, GrammaticalGender gender, string expected)
    {
        Assert.Equal(expected, number.ToWords(gender));
        Assert.Equal(number, expected.ToNumber(CultureInfo.CurrentCulture));
    }

    [Fact]
    public void ToNumberReadsFeminineWords()
    {
        for (var number = 0; number < 2000; number++)
        {
            Assert.Equal(number, number.ToWords(GrammaticalGender.Feminine).ToNumber(CultureInfo.CurrentCulture));
        }
    }

    [Fact]
    public void ToWordsUsesTheGenderWithAWordForm() =>
        Assert.Equal("dwy", 2.ToWords(WordForm.Abbreviation, GrammaticalGender.Feminine));
}