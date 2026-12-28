namespace Humanizer.Tests.Localisation.ca;

[UseCulture("ca")]
public class CatalanOrdinalizeTests
{
    [Theory]
    [InlineData(1, "1r")]
    [InlineData(4, "4t")]
    [InlineData(10, "10è")]
    [InlineData(11, "11è")]
    [InlineData(12, "12è")]
    [InlineData(13, "13è")]
    [InlineData(14, "14è")]
    [InlineData(15, "15è")]
    [InlineData(21, "21r")]
    [InlineData(111, "111è")]
    [InlineData(1012, "1012è")]
    [InlineData(-11, "11è")]
    public void Ordinalize_UsesTheRegularSuffixFrom11To14(int number, string expected)
    {
        Assert.Equal(expected, number.Ordinalize());
        Assert.Equal(expected, number.Ordinalize(GrammaticalGender.Neuter));
    }

    [Fact]
    public void Ordinalize_KeepsTheFeminineSuffix() =>
        Assert.Equal("11a", 11.Ordinalize(GrammaticalGender.Feminine));
}