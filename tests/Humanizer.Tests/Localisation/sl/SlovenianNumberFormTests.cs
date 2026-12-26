namespace Humanizer.Tests.Localisation.sl;

[UseCulture("sl")]
public class SlovenianNumberFormTests
{
    [Theory]
    [InlineData(2, TimeUnit.Week, Tense.Past, "pred 2 tednoma")]
    [InlineData(3, TimeUnit.Week, Tense.Past, "pred 3 tedni")]
    [InlineData(5, TimeUnit.Week, Tense.Past, "pred 5 tedni")]
    [InlineData(2, TimeUnit.Week, Tense.Future, "čez 2 tedna")]
    [InlineData(3, TimeUnit.Week, Tense.Future, "čez 3 tedne")]
    [InlineData(5, TimeUnit.Week, Tense.Future, "čez 5 tednov")]
    public void DateUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, Tense tense, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("sl")).DateHumanize(unit, tense, count));
}