namespace Humanizer.Tests.Localisation.sq;

[UseCulture("sq")]
public class AlbanianGenderedNumberToWordsTests
{
    [Theory]
    [InlineData(3, GrammaticalGender.Feminine, "tri")]
    [InlineData(3, GrammaticalGender.Masculine, "tre")]
    [InlineData(13, GrammaticalGender.Feminine, "trembëdhjetë")]
    [InlineData(23, GrammaticalGender.Feminine, "njëzet e tri")]
    [InlineData(93, GrammaticalGender.Feminine, "nëntëdhjetë e tri")]
    [InlineData(103, GrammaticalGender.Feminine, "njëqind e tri")]
    [InlineData(300, GrammaticalGender.Feminine, "treqind")]
    [InlineData(3_003, GrammaticalGender.Feminine, "tre mijë e tri")]
    public void ToWordsUsesTheGender(long number, GrammaticalGender gender, string expected)
    {
        Assert.Equal(expected, number.ToWords(gender));
        Assert.Equal(number, expected.ToNumber(CultureInfo.CurrentCulture));
    }
}