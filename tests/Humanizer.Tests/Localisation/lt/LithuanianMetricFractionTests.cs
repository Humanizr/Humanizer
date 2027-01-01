namespace Humanizer.Tests.Localisation.lt;

[UseCulture("lt")]
public class LithuanianMetricFractionTests
{
    [Theory]
    [InlineData(1.5E3, "1,5 tūkstančio")]
    [InlineData(1E6, "1 milijonas")]
    [InlineData(1.5E6, "1,5 milijono")]
    [InlineData(2E6, "2 milijonai")]
    [InlineData(10E6, "10 milijonų")]
    [InlineData(2.5E9, "2,5 milijardo")]
    public void ToMetric_UsesTheFractionFormOfTheScaleWord(double input, string expected) =>
        Assert.Equal(expected, input.ToMetric(MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseScaleWord));
}