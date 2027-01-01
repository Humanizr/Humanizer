namespace Humanizer.Tests.Localisation.pl;

[UseCulture("pl")]
public class PolishMetricFractionTests
{
    [Theory]
    [InlineData(1.5E3, "1,5 tysiąca")]
    [InlineData(1E6, "1 milion")]
    [InlineData(1.5E6, "1,5 miliona")]
    [InlineData(2E6, "2 miliony")]
    [InlineData(5E6, "5 milionów")]
    [InlineData(22E6, "22 miliony")]
    [InlineData(2.5E9, "2,5 miliarda")]
    public void ToMetric_UsesTheFractionFormOfTheScaleWord(double input, string expected) =>
        Assert.Equal(expected, input.ToMetric(MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseScaleWord));
}