namespace Humanizer.Tests.Localisation.be;

[UseCulture("be")]
public class BelarusianOrdinalizeTests
{
    [Theory]
    [InlineData(2, "2-і")]
    [InlineData(3, "3-і")]
    [InlineData(11, "11-ы")]
    [InlineData(12, "12-ы")]
    [InlineData(13, "13-ы")]
    [InlineData(14, "14-ы")]
    [InlineData(22, "22-і")]
    [InlineData(23, "23-і")]
    [InlineData(102, "102-і")]
    [InlineData(112, "112-ы")]
    [InlineData(1013, "1013-ы")]
    [InlineData(-12, "-12-ы")]
    public void Ordinalize_UsesTheRegularSuffixFor12And13(int number, string expected) =>
        Assert.Equal(expected, number.Ordinalize());

    [Fact]
    public void Ordinalize_KeepsTheFeminineAndNeuterSuffixes()
    {
        Assert.Equal("12-я", 12.Ordinalize(GrammaticalGender.Feminine));
        Assert.Equal("12-е", 12.Ordinalize(GrammaticalGender.Neuter));
    }
}