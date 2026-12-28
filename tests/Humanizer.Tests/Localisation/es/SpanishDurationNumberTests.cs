namespace Humanizer.Tests.Localisation.es;

[UseCulture("es")]
public class SpanishDurationNumberTests
{
    [Theory]
    [InlineData(TimeUnit.Hour, 21, "veintiuna horas")]
    [InlineData(TimeUnit.Hour, 31, "treinta y una horas")]
    [InlineData(TimeUnit.Week, 21, "veintiuna semanas")]
    [InlineData(TimeUnit.Second, 21, "veintiún segundos")]
    [InlineData(TimeUnit.Minute, 31, "treinta y un minutos")]
    [InlineData(TimeUnit.Day, 21, "veintiún días")]
    [InlineData(TimeUnit.Month, 101, "ciento un meses")]
    [InlineData(TimeUnit.Year, 21, "veintiún años")]
    [InlineData(TimeUnit.Hour, 22, "veintidós horas")]
    public void DurationWordsAgreeWithTheUnit(TimeUnit unit, int count, string expected) =>
        Assert.Equal(expected, Configurator.GetFormatter(new("es")).TimeSpanHumanize(unit, count, toWords: true));
}