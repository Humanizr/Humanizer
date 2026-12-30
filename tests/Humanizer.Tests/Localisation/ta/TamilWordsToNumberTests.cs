namespace Humanizer.Tests.Localisation.ta;

[UseCulture("ta")]
public class TamilWordsToNumberTests
{
    [Theory]
    [InlineData("பதினொன்று", 11)]
    [InlineData("பன்னிரண்டு", 12)]
    [InlineData("பனிரெண்டு", 12)]
    [InlineData("பன்னிரண்டாயிரம்", 12_000)]
    [InlineData("பனிரெண்டாயிரம்", 12_000)]
    [InlineData("இருபது", 20)]
    [InlineData("தொண்ணூற்றி ஒன்பது", 99)]
    [InlineData("இரண்டாயிரம்", 2_000)]
    [InlineData("இருபத்து ஓராயிரம்", 21_000)]
    [InlineData("தொண்ணூறாயிரம்", 90_000)]
    [InlineData("கழித்தல் முப்பத்து இரண்டாயிரத்து ஐந்து", -32_005)]
    [InlineData("நான்கு இலட்சத்து முப்பத்து இரண்டாயிரத்து ஐந்நூற்று ஒரு கோடியே ஏழாயிரத்து பதினெட்டு", 4_325_010_007_018)]
    public void ToNumber(string words, long expected) =>
        Assert.Equal(expected, words.ToNumber(CultureInfo.CurrentCulture));

    [Theory]
    [InlineData(1_234_567)]
    [InlineData(-98_765_432)]
    [InlineData(99_999_999_999_999)]
    public void ToNumberReadsWhatToWordsWrites(long number) =>
        Assert.Equal(number, number.ToWords().ToNumber(CultureInfo.CurrentCulture));

    [Fact]
    public void ToNumberReadsEveryNumberBelowOneLakh()
    {
        for (var number = 0L; number < 100_000; number++)
        {
            Assert.Equal(number, number.ToWords().ToNumber(CultureInfo.CurrentCulture));
        }
    }
}