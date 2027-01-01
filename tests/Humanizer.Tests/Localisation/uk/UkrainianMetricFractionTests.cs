namespace Humanizer.Tests.Localisation.uk;

[UseCulture("uk")]
public class UkrainianMetricFractionTests
{
    [Theory]
    [InlineData(1.5E3, "1,5 тисячі")]
    [InlineData(1E6, "1 мільйон")]
    [InlineData(1.5E6, "1,5 мільйона")]
    [InlineData(2E6, "2 мільйони")]
    [InlineData(5E6, "5 мільйонів")]
    [InlineData(2.5E9, "2,5 мільярда")]
    public void ToMetric_UsesTheFractionFormOfTheScaleWord(double input, string expected) =>
        Assert.Equal(expected, input.ToMetric(MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseScaleWord));
}