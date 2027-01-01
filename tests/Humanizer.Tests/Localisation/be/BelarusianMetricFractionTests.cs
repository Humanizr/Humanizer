namespace Humanizer.Tests.Localisation.be;

[UseCulture("be")]
public class BelarusianMetricFractionTests
{
    [Theory]
    [InlineData(1.5E3, "1,5 тысячы")]
    [InlineData(1E6, "1 мільён")]
    [InlineData(1.5E6, "1,5 мільёна")]
    [InlineData(2E6, "2 мільёны")]
    [InlineData(5E6, "5 мільёнаў")]
    [InlineData(2.5E9, "2,5 мільярда")]
    public void ToMetric_UsesTheFractionFormOfTheScaleWord(double input, string expected) =>
        Assert.Equal(expected, input.ToMetric(MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseScaleWord));
}