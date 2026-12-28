namespace Humanizer.Tests.Localisation.ru;

[UseCulture("ru")]
public class RussianMetricFractionTests
{
    [Theory]
    [InlineData(1.5E3, "1,5 тысячи")]
    [InlineData(1E6, "1 миллион")]
    [InlineData(1.5E6, "1,5 миллиона")]
    [InlineData(2E6, "2 миллиона")]
    [InlineData(5E6, "5 миллионов")]
    [InlineData(2.5E9, "2,5 миллиарда")]
    public void ToMetric_UsesTheFractionFormOfTheScaleWord(double input, string expected) =>
        Assert.Equal(expected, input.ToMetric(MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseScaleWord));
}