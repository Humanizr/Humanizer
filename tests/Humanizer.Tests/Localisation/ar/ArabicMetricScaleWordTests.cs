namespace Humanizer.Tests.Localisation.ar;

[UseCulture("ar")]
public class ArabicMetricScaleWordTests
{
    [Theory]
    [InlineData(1E6, "1 مليون")]
    [InlineData(1.5E6, "1.5 مليون")]
    [InlineData(2E6, "2 مليون")]
    [InlineData(3E6, "3 ملايين")]
    [InlineData(10E3, "10 آلاف")]
    [InlineData(11E3, "11 ألف")]
    [InlineData(21E6, "21 مليون")]
    [InlineData(100E6, "100 مليون")]
    [InlineData(103E6, "103 ملايين")]
    public void ToMetric_UsesTheScaleWordFormOfTheNumber(double input, string expected) =>
        Assert.Equal(expected, input.ToMetric(MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseScaleWord));
}