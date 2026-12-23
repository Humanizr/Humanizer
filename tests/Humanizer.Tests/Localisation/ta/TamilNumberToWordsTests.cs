namespace Humanizer.Tests.Localisation.ta;

[UseCulture("ta")]
public class TamilNumberToWordsTests
{
    [Theory]
    [InlineData(10_000_000, "ஒரு கோடி")]
    [InlineData(10_007_018, "ஒரு கோடியே ஏழாயிரத்து பதினெட்டு")]
    [InlineData(1_000_000_000, "நூறு கோடி")]
    [InlineData(1_010_000_000, "நூற்று ஒரு கோடி")]
    [InlineData(1_020_000_000, "நூற்று இரண்டு கோடி")]
    [InlineData(2_010_000_000, "இருநூற்று ஒரு கோடி")]
    [InlineData(10_010_000_000, "ஆயிரத்து ஒரு கோடி")]
    public void ToWordsKeepsTheWholeCroreCount(long number, string expected) =>
        Assert.Equal(expected, number.ToWords());

    [Fact]
    public void ToNumberReadsTheHundredsOfTheCroreCount()
    {
        for (var hundreds = 100L; hundreds < 1000; hundreds += 100)
        {
            var exact = hundreds * 10_000_000;
            var withOne = (hundreds + 1) * 10_000_000;

            Assert.Equal(exact, exact.ToWords().ToNumber(CultureInfo.CurrentCulture));
            Assert.Equal(withOne, withOne.ToWords().ToNumber(CultureInfo.CurrentCulture));
        }
    }
}