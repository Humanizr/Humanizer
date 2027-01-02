namespace Humanizer.Tests.Localisation.zuZA;

[UseCulture("zu-ZA")]
public class ZuluRelativeDateTests
{
    [Theory]
    [InlineData(1, TimeUnit.Millisecond, Tense.Past, "1 imilisekhondi eledlule")]
    [InlineData(1, TimeUnit.Millisecond, Tense.Future, "1 imilisekhondi elizayo")]
    [InlineData(20, TimeUnit.Millisecond, Tense.Past, "20 amamilisekhondi edlule")]
    [InlineData(20, TimeUnit.Millisecond, Tense.Future, "20 amamilisekhondi ezayo")]
    [InlineData(1, TimeUnit.Second, Tense.Past, "1 isekhondi eledlule")]
    [InlineData(1, TimeUnit.Second, Tense.Future, "1 isekhondi elizayo")]
    [InlineData(3, TimeUnit.Second, Tense.Past, "3 amasekhondi edlule")]
    [InlineData(3, TimeUnit.Second, Tense.Future, "3 amasekhondi ezayo")]
    [InlineData(1, TimeUnit.Minute, Tense.Past, "1 iminithi eledlule")]
    [InlineData(1, TimeUnit.Minute, Tense.Future, "1 iminithi elizayo")]
    [InlineData(5, TimeUnit.Minute, Tense.Past, "5 amaminithi edlule")]
    [InlineData(5, TimeUnit.Minute, Tense.Future, "5 amaminithi ezayo")]
    [InlineData(1, TimeUnit.Hour, Tense.Past, "1 ihora eledlule")]
    [InlineData(1, TimeUnit.Hour, Tense.Future, "1 ihora elizayo")]
    [InlineData(21, TimeUnit.Hour, Tense.Past, "21 amahora edlule")]
    [InlineData(21, TimeUnit.Hour, Tense.Future, "21 amahora ezayo")]
    [InlineData(3, TimeUnit.Day, Tense.Past, "3 izinsuku ezedlule")]
    [InlineData(3, TimeUnit.Day, Tense.Future, "3 izinsuku ezizayo")]
    [InlineData(1, TimeUnit.Week, Tense.Past, "1 iviki eledlule")]
    [InlineData(1, TimeUnit.Week, Tense.Future, "1 iviki elizayo")]
    [InlineData(2, TimeUnit.Week, Tense.Past, "2 amaviki edlule")]
    [InlineData(2, TimeUnit.Week, Tense.Future, "2 amaviki ezayo")]
    [InlineData(1, TimeUnit.Month, Tense.Past, "1 inyanga edlule")]
    [InlineData(1, TimeUnit.Month, Tense.Future, "1 inyanga ezayo")]
    [InlineData(11, TimeUnit.Month, Tense.Past, "11 izinyanga ezedlule")]
    [InlineData(11, TimeUnit.Month, Tense.Future, "11 izinyanga ezizayo")]
    [InlineData(1, TimeUnit.Year, Tense.Past, "1 unyaka odlule")]
    [InlineData(1, TimeUnit.Year, Tense.Future, "1 unyaka ozayo")]
    [InlineData(10, TimeUnit.Year, Tense.Past, "10 iminyaka edlule")]
    [InlineData(10, TimeUnit.Year, Tense.Future, "10 iminyaka ezayo")]
    public void DateHumanize_AgreesWithTheNounClass(int count, TimeUnit unit, Tense tense, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(CultureInfo.CurrentCulture).DateHumanize(unit, tense, count));
}