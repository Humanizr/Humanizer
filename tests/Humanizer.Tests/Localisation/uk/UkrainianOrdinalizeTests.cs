namespace uk;

[UseCulture("uk-UA")]
public class UkrainianOrdinalizeTests
{
    [Theory]
    [InlineData(3, "3-я", "3-є")]
    [InlineData(12, "12-а", "12-е")]
    [InlineData(13, "13-а", "13-е")]
    [InlineData(14, "14-а", "14-е")]
    [InlineData(23, "23-я", "23-є")]
    [InlineData(103, "103-я", "103-є")]
    [InlineData(113, "113-а", "113-е")]
    [InlineData(1013, "1013-а", "1013-е")]
    [InlineData(-13, "-13-а", "-13-е")]
    public void Ordinalize_UsesTheRegularSuffixFor13(int number, string feminine, string neuter)
    {
        Assert.Equal(feminine, number.Ordinalize(GrammaticalGender.Feminine));
        Assert.Equal(neuter, number.Ordinalize(GrammaticalGender.Neuter));
    }

    [Fact]
    public void Ordinalize_KeepsTheMasculineSuffix() =>
        Assert.Equal("13-й", 13.Ordinalize());
}