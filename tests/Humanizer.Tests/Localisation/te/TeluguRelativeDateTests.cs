namespace Humanizer.Tests.Localisation.te;

[UseCulture("te")]
public class TeluguRelativeDateTests
{
    [Theory]
    [InlineData(5, TimeUnit.Second, Tense.Past, "5 సెకన్ల క్రితం")]
    [InlineData(5, TimeUnit.Minute, Tense.Past, "5 నిమిషాల క్రితం")]
    [InlineData(5, TimeUnit.Hour, Tense.Past, "5 గంటల క్రితం")]
    [InlineData(5, TimeUnit.Day, Tense.Past, "5 రోజుల క్రితం")]
    [InlineData(5, TimeUnit.Week, Tense.Past, "5 వారాల క్రితం")]
    [InlineData(5, TimeUnit.Month, Tense.Past, "5 నెలల క్రితం")]
    [InlineData(5, TimeUnit.Year, Tense.Past, "5 సంవత్సరాల క్రితం")]
    [InlineData(5, TimeUnit.Minute, Tense.Future, "5 నిమిషాల తర్వాత")]
    [InlineData(5, TimeUnit.Year, Tense.Future, "5 సంవత్సరాల తర్వాత")]
    public void DateUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, Tense tense, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("te")).DateHumanize(unit, tense, count));

    [Theory]
    [InlineData(5, TimeUnit.Minute, "5 నిమిషాలు")]
    public void DurationUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("te")).TimeSpanHumanize(unit, count));
}