namespace Humanizer.Tests.Localisation.ro;

[UseCulture("ro")]
public class RomanianMetricScaleWordTests
{
    [Theory]
    [InlineData(1E6, "1 milion")]
    [InlineData(1.5E6, "1,5 milioane")]
    [InlineData(2E6, "2 milioane")]
    [InlineData(19E6, "19 milioane")]
    [InlineData(20E6, "20 de milioane")]
    [InlineData(21E3, "21 de mii")]
    [InlineData(100E9, "100 de miliarde")]
    [InlineData(101E6, "101 milioane")]
    public void ToMetric_UsesTheScaleWordFormOfTheNumber(double input, string expected) =>
        Assert.Equal(expected, input.ToMetric(MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseScaleWord));
}