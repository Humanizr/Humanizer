namespace Humanizer.Tests.Localisation.cs;

[UseCulture("cs")]
public class CzechDurationGenderTests
{
    [Theory]
    [InlineData(TimeUnit.Second, 2, "dvě sekundy")]
    [InlineData(TimeUnit.Minute, 2, "dvě minuty")]
    [InlineData(TimeUnit.Hour, 2, "dvě hodiny")]
    [InlineData(TimeUnit.Hour, 5, "pět hodin")]
    [InlineData(TimeUnit.Hour, 22, "dvacet dvě hodin")]
    [InlineData(TimeUnit.Day, 2, "dva dny")]
    [InlineData(TimeUnit.Week, 2, "dva týdny")]
    [InlineData(TimeUnit.Month, 2, "dva měsíce")]
    [InlineData(TimeUnit.Year, 2, "dva roky")]
    public void DurationWordsAgreeWithTheUnit(TimeUnit unit, int count, string expected) =>
        Assert.Equal(expected, Configurator.GetFormatter(new("cs")).TimeSpanHumanize(unit, count, toWords: true));
}