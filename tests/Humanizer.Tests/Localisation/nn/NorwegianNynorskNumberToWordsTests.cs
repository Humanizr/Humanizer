namespace Humanizer.Tests.Localisation.nn;

[UseCulture("nn")]
public class NorwegianNynorskNumberToWordsTests
{
    [Theory]
    [InlineData(1, "ein")]
    [InlineData(21, "tjueein")]
    [InlineData(101, "hundreogein")]
    [InlineData(1_100, "eittuseneitthundre")]
    [InlineData(1_000_000, "ein million")]
    [InlineData(2_000_000, "to millionar")]
    [InlineData(3_000_000_000, "tre milliardar")]
    [InlineData(4_000_000_000_000, "fire billionar")]
    public void ToWords(long number, string expected) =>
        Assert.Equal(expected, number.ToWords());

    [Theory]
    [InlineData(GrammaticalGender.Masculine, "ein")]
    [InlineData(GrammaticalGender.Feminine, "ei")]
    [InlineData(GrammaticalGender.Neuter, "eitt")]
    public void ToWordsUsesTheGender(GrammaticalGender gender, string expected) =>
        Assert.Equal(expected, 1.ToWords(gender));

    [Fact]
    public void ToNumberReadsWhatToWordsWrites()
    {
        for (var number = 0; number < 2_000; number++)
        {
            Assert.Equal(number, number.ToWords().ToNumber(CultureInfo.CurrentCulture));
        }
    }
}