namespace Humanizer.Tests.Localisation.srLatn;

[UseCulture("sr-Latn")]
public class SerbianLatinWordsToNumberTests
{
    [Theory]
    [InlineData("- pet", -5)]
    [InlineData("minus pet", -5)]
    [InlineData("petdeset", 50)]
    [InlineData("pedeset", 50)]
    [InlineData("šezdeset", 60)]
    [InlineData("sezdeset", 60)]
    [InlineData("devetdeset", 90)]
    [InlineData("dve hiljade", 2000)]
    [InlineData("pet milijardi", 5000000000)]
    public void ToNumber(string words, long expected) =>
        Assert.Equal(expected, words.ToNumber(CultureInfo.CurrentCulture));

    [Fact]
    public void ToNumberReadsWhatToWordsWrites()
    {
        for (var number = -999; number < 10_000; number++)
        {
            Assert.Equal(number, number.ToWords().ToNumber(CultureInfo.CurrentCulture));
        }
    }
}