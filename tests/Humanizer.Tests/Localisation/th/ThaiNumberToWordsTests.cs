namespace Humanizer.Tests.Localisation.th;

[UseCulture("th")]
public class ThaiNumberToWordsTests
{
    [Theory]
    [InlineData(1, "หนึ่ง")]
    [InlineData(11, "สิบเอ็ด")]
    [InlineData(20, "ยี่สิบ")]
    [InlineData(21, "ยี่สิบเอ็ด")]
    [InlineData(22, "ยี่สิบสอง")]
    [InlineData(91, "เก้าสิบเอ็ด")]
    [InlineData(101, "หนึ่งร้อยหนึ่ง")]
    [InlineData(131, "หนึ่งร้อยสามสิบเอ็ด")]
    [InlineData(21_000_021, "ยี่สิบเอ็ดล้านยี่สิบเอ็ด")]
    [InlineData(-41, "ลบสี่สิบเอ็ด")]
    public void ToWords(int number, string expected) =>
        Assert.Equal(expected, number.ToWords());

    [Theory]
    [InlineData(0, "ที่ศูนย์")]
    [InlineData(1, "ที่หนึ่ง")]
    [InlineData(2, "ที่สอง")]
    [InlineData(21, "ที่ยี่สิบเอ็ด")]
    [InlineData(100, "ที่หนึ่งร้อย")]
    [InlineData(-2, "ลบที่สอง")]
    public void ToOrdinalWords(int number, string expected) =>
        Assert.Equal(expected, number.ToOrdinalWords());

    [Fact]
    public void ToNumberReadsWhatToWordsWrites()
    {
        for (var number = 0; number < 1_000; number++)
        {
            Assert.Equal(number, number.ToWords().ToNumber(CultureInfo.CurrentCulture));
        }
    }

    [Fact]
    public void ToNumberReadsWhatToOrdinalWordsWrites()
    {
        for (var number = -1_000; number < 1_000; number++)
        {
            Assert.Equal(number, number.ToOrdinalWords().ToNumber(CultureInfo.CurrentCulture));
        }
    }

    [Theory]
    [InlineData("ยี่สิบหนึ่ง", 21)]
    [InlineData("ยี่สิบเอ็ด", 21)]
    public void ToNumberReadsBothForms(string words, int expected) =>
        Assert.Equal(expected, words.ToNumber(CultureInfo.CurrentCulture));
}