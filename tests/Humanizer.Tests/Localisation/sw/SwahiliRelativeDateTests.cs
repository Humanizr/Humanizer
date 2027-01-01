namespace Humanizer.Tests.Localisation.sw;

[UseCulture("sw")]
public class SwahiliRelativeDateTests
{
    [Theory]
    [InlineData(1, TimeUnit.Day, Tense.Past, "jana")]
    [InlineData(1, TimeUnit.Day, Tense.Future, "kesho")]
    [InlineData(2, TimeUnit.Day, Tense.Past, "siku 2 zilizopita")]
    [InlineData(2, TimeUnit.Day, Tense.Future, "baada ya siku 2")]
    [InlineData(5, TimeUnit.Millisecond, Tense.Past, "milisekunde 5 zilizopita")]
    [InlineData(5, TimeUnit.Second, Tense.Past, "sekunde 5 zilizopita")]
    [InlineData(5, TimeUnit.Minute, Tense.Past, "dakika 5 zilizopita")]
    [InlineData(5, TimeUnit.Hour, Tense.Past, "saa 5 zilizopita")]
    [InlineData(5, TimeUnit.Week, Tense.Past, "wiki 5 zilizopita")]
    [InlineData(5, TimeUnit.Year, Tense.Past, "miaka 5 iliyopita")]
    [InlineData(1, TimeUnit.Month, Tense.Past, "mwezi 1 uliopita")]
    [InlineData(2, TimeUnit.Month, Tense.Past, "miezi 2 iliyopita")]
    [InlineData(0, TimeUnit.Second, Tense.Future, "sasa")]
    public void DateHumanize_UsesSwahiliPhrases(int count, TimeUnit unit, Tense tense, string expected)
    {
        var formatter = Configurator.Formatters.ResolveForCulture(new CultureInfo("sw"));
        Assert.Equal(expected, formatter.DateHumanize(unit, tense, count));
    }

    [Fact]
    public void NullableDateHumanize_NullDateUsesSwahiliNeverPhrase()
    {
        DateTime? date = null;
        Assert.Equal("kamwe", date.Humanize(culture: new CultureInfo("sw")));
    }
}