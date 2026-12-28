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
    [InlineData(2, TimeUnit.Day, Tense.Future, "čez 2 dneva")]
    [InlineData(101, TimeUnit.Day, Tense.Past, "pred 101 dnevom")]
    [InlineData(101, TimeUnit.Day, Tense.Future, "čez 101 dan")]
    [InlineData(102, TimeUnit.Day, Tense.Future, "čez 102 dneva")]
    [InlineData(101, TimeUnit.Year, Tense.Past, "pred 101 letom")]
    [InlineData(101, TimeUnit.Year, Tense.Future, "čez 101 leto")]
    [InlineData(102, TimeUnit.Year, Tense.Past, "pred 102 letoma")]
    [InlineData(103, TimeUnit.Year, Tense.Future, "čez 103 leta")]
    [InlineData(111, TimeUnit.Year, Tense.Future, "čez 111 let")]
    public void DateUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, Tense tense, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("sl")).DateHumanize(unit, tense, count));

    [Theory]
    [InlineData(101, TimeUnit.Millisecond, "101 milisekunda")]
    [InlineData(101, TimeUnit.Second, "101 sekunda")]
    [InlineData(101, TimeUnit.Minute, "101 minuta")]
    [InlineData(101, TimeUnit.Hour, "101 ura")]
    [InlineData(101, TimeUnit.Day, "101 dan")]
    [InlineData(101, TimeUnit.Week, "101 teden")]
    [InlineData(101, TimeUnit.Month, "101 mesec")]
    [InlineData(101, TimeUnit.Year, "101 leto")]
    [InlineData(102, TimeUnit.Day, "102 dneva")]
    [InlineData(103, TimeUnit.Hour, "103 ure")]
    [InlineData(105, TimeUnit.Hour, "105 ur")]
    [InlineData(111, TimeUnit.Hour, "111 ur")]
    public void DurationUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("sl")).TimeSpanHumanize(unit, count));

    [Theory]
    [InlineData(101, "101 megabajt")]
    [InlineData(102, "102 megabajta")]
    [InlineData(103, "103 megabajti")]
    [InlineData(105, "105 megabajtov")]
    public void ByteSizeUsesTheFormThatMatchesTheNumber(int count, string expected) =>
        Assert.Equal(expected, ByteSize.FromMegabytes(count).ToFullWords("0 MB", new CultureInfo("sl")));
}