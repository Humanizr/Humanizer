namespace Humanizer.Tests.Localisation.tr;

[UseCulture("tr")]
public class TurkishWordsToNumberTests
{
    [Theory]
    [InlineData(0, "sıfırıncı")]
    [InlineData(200, "iki yüzüncü")]
    [InlineData(201, "iki yüz birinci")]
    [InlineData(300, "üç yüzüncü")]
    [InlineData(999, "dokuz yüz doksan dokuzuncu")]
    [InlineData(1000, "bininci")]
    [InlineData(1001, "bin birinci")]
    [InlineData(1100, "bin yüzüncü")]
    [InlineData(2300, "iki bin üç yüzüncü")]
    [InlineData(300000, "üç yüz bininci")]
    [InlineData(1000000, "bir milyonuncu")]
    [InlineData(1001000, "bir milyon bininci")]
    [InlineData(1002000, "bir milyon iki bininci")]
    [InlineData(1000000000, "bir milyarıncı")]
    [InlineData(2000000004, "iki milyar dördüncü")]
    public void ToNumberReadsBackOrdinalWords(int number, string words)
    {
        Assert.Equal(words, number.ToOrdinalWords());
        Assert.Equal(number, words.ToNumber(CultureInfo.CurrentCulture));
    }

    [Theory]
    [InlineData("bir trilyonuncu", 1_000_000_000_000)]
    [InlineData("bir katrilyonuncu", 1_000_000_000_000_000)]
    [InlineData("bir kentilyonuncu", 1_000_000_000_000_000_000)]
    [InlineData("eksi üç yüzüncü", -300)]
    public void ToNumberReadsLargeAndNegativeOrdinals(string words, long expectedNumber) =>
        Assert.Equal(expectedNumber, words.ToNumber(CultureInfo.CurrentCulture));
}