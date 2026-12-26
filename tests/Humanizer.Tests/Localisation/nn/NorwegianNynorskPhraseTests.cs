namespace Humanizer.Tests.Localisation.nn;

[UseCulture("nn")]
public class NorwegianNynorskPhraseTests
{
    [Theory]
    [InlineData(1, TimeUnit.Minute, Tense.Past, "for eitt minutt sidan")]
    [InlineData(5, TimeUnit.Minute, Tense.Past, "for 5 minutt sidan")]
    [InlineData(5, TimeUnit.Minute, Tense.Future, "om 5 minutt")]
    [InlineData(5, TimeUnit.Hour, Tense.Past, "for 5 timar sidan")]
    [InlineData(1, TimeUnit.Day, Tense.Past, "i går")]
    [InlineData(2, TimeUnit.Day, Tense.Past, "for 2 dagar sidan")]
    [InlineData(1, TimeUnit.Day, Tense.Future, "i morgon")]
    [InlineData(1, TimeUnit.Week, Tense.Past, "for ei veke sidan")]
    [InlineData(2, TimeUnit.Week, Tense.Future, "om 2 veker")]
    [InlineData(2, TimeUnit.Month, Tense.Past, "for 2 månadar sidan")]
    [InlineData(5, TimeUnit.Year, Tense.Future, "om 5 år")]
    public void DateUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, Tense tense, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("nn")).DateHumanize(unit, tense, count));

    [Theory]
    [InlineData(1, TimeUnit.Week, "1 veke")]
    [InlineData(2, TimeUnit.Week, "2 veker")]
    [InlineData(5, TimeUnit.Minute, "5 minutt")]
    [InlineData(2, TimeUnit.Hour, "2 timar")]
    [InlineData(2, TimeUnit.Day, "2 dagar")]
    [InlineData(2, TimeUnit.Month, "2 månadar")]
    public void DurationUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("nn")).TimeSpanHumanize(unit, count));

    [Fact]
    public void NowUsesNynorsk() =>
        Assert.Equal("no", Configurator.Formatters.ResolveForCulture(new("nn")).DateHumanize_Now());
}