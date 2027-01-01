namespace Humanizer.Tests.Localisation.sk;

[UseCulture("sk")]
public class SlovakMetricFractionTests
{
    [Theory]
    [InlineData(1.5E3, "1,5 tisíca")]
    [InlineData(1E6, "1 milión")]
    [InlineData(1.5E6, "1,5 milióna")]
    [InlineData(2E6, "2 milióny")]
    [InlineData(5E6, "5 miliónov")]
    [InlineData(2.5E9, "2,5 miliardy")]
    public void ToMetric_UsesTheFractionFormOfTheScaleWord(double input, string expected) =>
        Assert.Equal(expected, input.ToMetric(MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseScaleWord));
}