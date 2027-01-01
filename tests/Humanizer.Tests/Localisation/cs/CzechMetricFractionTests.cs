namespace Humanizer.Tests.Localisation.cs;

[UseCulture("cs")]
public class CzechMetricFractionTests
{
    [Theory]
    [InlineData(1.5E3, "1,5 tisíce")]
    [InlineData(1E6, "1 milion")]
    [InlineData(1.5E6, "1,5 milionu")]
    [InlineData(2E6, "2 miliony")]
    [InlineData(5E6, "5 milionů")]
    [InlineData(2.5E9, "2,5 miliardy")]
    public void ToMetric_UsesTheFractionFormOfTheScaleWord(double input, string expected) =>
        Assert.Equal(expected, input.ToMetric(MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseScaleWord));
}