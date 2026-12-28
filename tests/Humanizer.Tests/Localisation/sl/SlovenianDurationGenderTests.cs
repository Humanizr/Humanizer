namespace Humanizer.Tests.Localisation.sl;

[UseCulture("sl")]
public class SlovenianDurationGenderTests
{
    [Theory]
    [InlineData(TimeUnit.Second, 2, "dve sekundi")]
    [InlineData(TimeUnit.Minute, 2, "dve minuti")]
    [InlineData(TimeUnit.Hour, 2, "dve uri")]
    [InlineData(TimeUnit.Hour, 3, "tri ure")]
    [InlineData(TimeUnit.Day, 2, "dva dneva")]
    [InlineData(TimeUnit.Week, 2, "dva tedna")]
    [InlineData(TimeUnit.Month, 2, "dva meseca")]
    [InlineData(TimeUnit.Year, 2, "dve leti")]
    public void DurationWordsAgreeWithTheUnit(TimeUnit unit, int count, string expected) =>
        Assert.Equal(expected, Configurator.GetFormatter(new("sl")).TimeSpanHumanize(unit, count, toWords: true));
}