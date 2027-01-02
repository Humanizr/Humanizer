namespace Humanizer.Tests.Localisation.id;

[UseCulture("id")]
public class IndonesianNumberToWordsTests
{
    [Theory]
    [InlineData(0, "kenol")]
    [InlineData(1, "pertama")]
    [InlineData(2, "kedua")]
    [InlineData(8, "kedelapan")]
    [InlineData(10, "kesepuluh")]
    [InlineData(21, "kedua puluh satu")]
    [InlineData(100, "keseratus")]
    [InlineData(121, "keseratus dua puluh satu")]
    [InlineData(-121, "minus keseratus dua puluh satu")]
    [InlineData(120_000, "keseratus dua puluh ribu")]
    public void ToOrdinalWords(int number, string expected)
    {
        Assert.Equal(expected, number.ToOrdinalWords());
        Assert.Equal(number, expected.ToNumber(CultureInfo.CurrentCulture));
        Assert.True(expected.TryToNumber(out var parsed, CultureInfo.CurrentCulture));
        Assert.Equal(number, parsed);
    }

    [Fact]
    public void ToNumberReadsWhatToOrdinalWordsWrites()
    {
        for (var number = -2_000; number < 2_000; number++)
        {
            Assert.Equal(number, number.ToOrdinalWords().ToNumber(CultureInfo.CurrentCulture));
        }
    }
}