namespace Humanizer.Tests.Localisation.ta;

[UseCulture("ta")]
public class TamilRelativeDateTests
{
    [Theory]
    [InlineData(1, TimeUnit.Minute, Tense.Past, "1 நிமிடத்திற்கு முன்")]
    [InlineData(5, TimeUnit.Second, Tense.Past, "5 வினாடிகளுக்கு முன்")]
    [InlineData(5, TimeUnit.Minute, Tense.Past, "5 நிமிடங்களுக்கு முன்")]
    [InlineData(5, TimeUnit.Hour, Tense.Past, "5 மணிநேரம் முன்")]
    [InlineData(5, TimeUnit.Day, Tense.Past, "5 நாட்களுக்கு முன்")]
    [InlineData(5, TimeUnit.Week, Tense.Past, "5 வாரங்களுக்கு முன்")]
    [InlineData(5, TimeUnit.Month, Tense.Past, "5 மாதங்களுக்கு முன்")]
    [InlineData(5, TimeUnit.Year, Tense.Past, "5 ஆண்டுகளுக்கு முன்")]
    [InlineData(1, TimeUnit.Minute, Tense.Future, "1 நிமிடத்தில்")]
    [InlineData(5, TimeUnit.Hour, Tense.Future, "5 மணிநேரத்தில்")]
    public void DateUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, Tense tense, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("ta")).DateHumanize(unit, tense, count));

    [Theory]
    [InlineData(5, TimeUnit.Minute, "5 நிமிடங்கள்")]
    public void DurationUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("ta")).TimeSpanHumanize(unit, count));
}