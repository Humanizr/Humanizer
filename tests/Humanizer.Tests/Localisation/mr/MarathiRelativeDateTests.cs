namespace Humanizer.Tests.Localisation.mr;

[UseCulture("mr")]
public class MarathiRelativeDateTests
{
    [Theory]
    [InlineData(1, TimeUnit.Minute, Tense.Past, "एका मिनिटापूर्वी")]
    [InlineData(5, TimeUnit.Second, Tense.Past, "5 सेकंदांपूर्वी")]
    [InlineData(5, TimeUnit.Minute, Tense.Past, "5 मिनिटांपूर्वी")]
    [InlineData(5, TimeUnit.Hour, Tense.Past, "5 तासांपूर्वी")]
    [InlineData(5, TimeUnit.Day, Tense.Past, "5 दिवसांपूर्वी")]
    [InlineData(5, TimeUnit.Week, Tense.Past, "5 आठवड्यांपूर्वी")]
    [InlineData(5, TimeUnit.Month, Tense.Past, "5 महिन्यांपूर्वी")]
    [InlineData(5, TimeUnit.Year, Tense.Past, "5 वर्षांपूर्वी")]
    [InlineData(5, TimeUnit.Minute, Tense.Future, "5 मिनिटांनंतर")]
    public void DateUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, Tense tense, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("mr")).DateHumanize(unit, tense, count));

    [Theory]
    [InlineData(5, TimeUnit.Minute, "5 मिनिटे")]
    public void DurationUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("mr")).TimeSpanHumanize(unit, count));
}