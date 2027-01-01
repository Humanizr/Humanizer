namespace Humanizer.Tests.Localisation.sr_Latn;

[UseCulture("sr-Latn")]
public class SerbianLatinDurationGenderTests
{
    [Theory]
    [InlineData(TimeUnit.Second, 2, "dve sekunde")]
    [InlineData(TimeUnit.Minute, 2, "dva minuta")]
    [InlineData(TimeUnit.Minute, 21, "dvadeset jedan minut")]
    [InlineData(TimeUnit.Hour, 2, "dva sata")]
    [InlineData(TimeUnit.Day, 2, "dva dana")]
    [InlineData(TimeUnit.Week, 2, "dve nedelje")]
    [InlineData(TimeUnit.Month, 2, "dva meseca")]
    [InlineData(TimeUnit.Year, 2, "dve godine")]
    [InlineData(TimeUnit.Year, 21, "dvadeset jedna godina")]
    public void DurationWordsAgreeWithTheUnit(TimeUnit unit, int count, string expected) =>
        Assert.Equal(expected, Configurator.GetFormatter(new("sr-Latn")).TimeSpanHumanize(unit, count, toWords: true));
}