namespace Humanizer.Tests.Localisation.my;

[UseCulture("my")]
public class BurmeseWordsToNumberTests
{
    [Theory]
    [InlineData("တစ်ရာကုဋေ", 1_000_000_000)]
    [InlineData("တစ်ရာ နှစ်ဆယ့်သုံးကုဋေ", 1_230_000_000)]
    [InlineData("တစ်ထောင် နှစ်ရာ သုံးဆယ့်လေးကုဋေ", 12_340_000_000)]
    [InlineData("တစ်သိန်းကုဋေ", 1_000_000_000_000)]
    [InlineData("တစ်သောင်းကောဋိ", 1_000_000_000_000_000_000)]
    [InlineData("ဆယ့်တစ်သန်း တစ်ကုဋေ တစ်", 21_000_001)]
    [InlineData("တစ်ကောဋိ တစ်ထောင် နှစ်ရာ သုံးဆယ့်လေးကုဋေ", 100_012_340_000_000)]
    public void ToNumber(string words, long expected) =>
        Assert.Equal(expected, words.ToNumber(CultureInfo.CurrentCulture));

    [Theory]
    [InlineData(99_999_999_999_999)]
    [InlineData(100_000_010_000_000)]
    [InlineData(5_021_003_002_001_011)]
    [InlineData(long.MaxValue)]
    [InlineData(long.MinValue)]
    public void ToNumberReadsWhatToWordsWrites(long number) =>
        Assert.Equal(number, number.ToWords().ToNumber(CultureInfo.CurrentCulture));

    [Fact]
    public void ToNumberReadsEveryCroreCountBelowTenThousand()
    {
        for (var count = 1L; count < 10_000; count++)
        {
            var number = count * 10_000_000;
            Assert.Equal(number, number.ToWords().ToNumber(CultureInfo.CurrentCulture));
        }
    }

    [Fact]
    public void TryToNumberRejectsValuesAboveLongMaxValue() =>
        Assert.False("တစ်သိန်းကောဋိ".TryToNumber(out _, CultureInfo.CurrentCulture));
}