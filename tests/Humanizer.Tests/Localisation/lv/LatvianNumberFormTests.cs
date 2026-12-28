namespace Humanizer.Tests.Localisation.lv;

[UseCulture("lv")]
public class LatvianNumberFormTests
{
    [Theory]
    [InlineData(21, TimeUnit.Minute, Tense.Past, "pirms 21 minūtes")]
    [InlineData(21, TimeUnit.Week, Tense.Future, "pēc 21 nedēļas")]
    [InlineData(11, TimeUnit.Minute, Tense.Past, "pirms 11 minūtēm")]
    public void DateUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, Tense tense, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("lv")).DateHumanize(unit, tense, count));

    [Theory]
    [InlineData(2, TimeUnit.Day, "2 dienas")]
    [InlineData(11, TimeUnit.Day, "11 dienas")]
    [InlineData(21, TimeUnit.Minute, "21 minūte")]
    [InlineData(21, TimeUnit.Day, "21 diena")]
    [InlineData(21, TimeUnit.Month, "21 mēnesis")]
    [InlineData(21, TimeUnit.Year, "21 gads")]
    [InlineData(101, TimeUnit.Day, "101 diena")]
    [InlineData(111, TimeUnit.Day, "111 dienas")]
    public void DurationUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("lv")).TimeSpanHumanize(unit, count));

    [Theory]
    [InlineData(21, TimeUnit.Day, "21 diena")]
    [InlineData(147, TimeUnit.Week, "21 nedēļa")]
    [InlineData(640, TimeUnit.Month, "21 mēnesis")]
    [InlineData(7671, TimeUnit.Year, "21 gads")]
    [InlineData(4019, TimeUnit.Year, "11 gadi")]
    public void NominativeUsesTheFormThatMatchesTheNumber(int days, TimeUnit maxUnit, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).HumanizeWithCase(GrammaticalCase.Nominative, maxUnit: maxUnit));

    [Theory]
    [InlineData(1, "1 megabaits")]
    [InlineData(2, "2 megabaiti")]
    [InlineData(11, "11 megabaiti")]
    [InlineData(21, "21 megabaits")]
    [InlineData(101, "101 megabaits")]
    [InlineData(111, "111 megabaiti")]
    public void ByteSizeUsesTheFormThatMatchesTheNumber(int count, string expected) =>
        Assert.Equal(expected, ByteSize.FromMegabytes(count).ToFullWords("0 MB", new CultureInfo("lv")));
}