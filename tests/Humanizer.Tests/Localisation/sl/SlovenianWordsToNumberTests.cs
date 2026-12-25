namespace Humanizer.Tests.Localisation.sl;

[UseCulture("sl")]
public class SlovenianWordsToNumberTests
{
    [Theory]
    [InlineData("tri milijone", 3_000_000)]
    [InlineData("tri milijoni", 3_000_000)]
    [InlineData("dve milijardi", 2_000_000_000)]
    [InlineData("tri milijarde", 3_000_000_000)]
    [InlineData("pet milijard", 5_000_000_000)]
    public void ToNumber(string words, long expected) =>
        Assert.Equal(expected, words.ToNumber(CultureInfo.CurrentCulture));

    [Theory]
    [InlineData(1_000_000)]
    [InlineData(1_000_000_000)]
    [InlineData(1_000_000_000_000)]
    [InlineData(1_000_000_000_000_000)]
    [InlineData(1_000_000_000_000_000_000)]
    public void ToNumberReadsEveryScaleForm(long scale)
    {
        for (var count = 1; count <= 9; count++)
        {
            var number = count * scale;
            Assert.Equal(number, number.ToWords().ToNumber(CultureInfo.CurrentCulture));
            Assert.Equal(-number, (-number).ToWords().ToNumber(CultureInfo.CurrentCulture));
        }
    }
}