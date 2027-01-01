namespace Humanizer.Tests.Localisation.sv;

[UseCulture("sv-SE")]
public class SwedishMetricTests
{
    [Theory]
    [InlineData(2E3, "2 tusen")]
    [InlineData(1E6, "1 miljon")]
    [InlineData(1.5E6, "1,5 miljoner")]
    [InlineData(2E6, "2 miljoner")]
    [InlineData(1E9, "1 miljard")]
    [InlineData(2E9, "2 miljarder")]
    [InlineData(2E12, "2 biljoner")]
    public void ToMetric_UsesThePluralScaleWord(double input, string expected) =>
        Assert.Equal(expected, input.ToMetric(MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseScaleWord));
}