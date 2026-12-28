//The MIT License (MIT)

//Copyright (c) 2013-2014 Omar Khudeira (http://omar.io)

//Permission is hereby granted, free of charge, to any person obtaining a copy
//of this software and associated documentation files (the "Software"), to deal
//in the Software without restriction, including without limitation the rights
//to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
//copies of the Software, and to permit persons to whom the Software is
//furnished to do so, subject to the following conditions:

//The above copyright notice and this permission notice shall be included in
//all copies or substantial portions of the Software.

//THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
//IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
//FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
//AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
//LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
//OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
//THE SOFTWARE.

[UseCulture("en")]
public class ToFullWordsTests
{
    [Theory]
    [InlineData("da", 1.5, "1,5 kilobyte")]
    [InlineData("da", 2.5, "2,5 kilobytes")]
    [InlineData("fr", 1.5, "1,5 kilooctet")]
    [InlineData("fr", 2.5, "2,5 kilooctets")]
    [InlineData("pt-BR", 1.5, "1,5 kilobyte")]
    [InlineData("pt-BR", 2.5, "2,5 kilobytes")]
    [InlineData("en", 1.5, "1.5 kilobytes")]
    public void FractionsUseThePluralCategoryOfTheLocale(string cultureName, double kilobytes, string expected) =>
        Assert.Equal(expected, ByteSize.FromKilobytes(kilobytes).ToFullWords(provider: new CultureInfo(cultureName)));

    [Fact]
    public void ReturnsSingularBit() =>
        Assert.Equal("1 bit", ByteSize.FromBits(1).ToFullWords());

    [Fact]
    public void ReturnsPluralBits() =>
        Assert.Equal("2 bits", ByteSize.FromBits(2).ToFullWords());

    [Fact]
    public void ReturnsSingularByte() =>
        Assert.Equal("1 byte", ByteSize.FromBytes(1).ToFullWords());

    [Fact]
    public void ReturnsPluralBytes() =>
        Assert.Equal("10 bytes", ByteSize.FromBytes(10).ToFullWords());

    [Fact]
    public void ReturnsSingularKiloByte() =>
        Assert.Equal("1 kilobyte", ByteSize.FromKilobytes(1).ToFullWords());

    [Fact]
    public void ReturnsPluralKilobytes() =>
        Assert.Equal("10 kilobytes", ByteSize.FromKilobytes(10).ToFullWords());

    [Fact]
    public void ReturnsSingularMegabyte() =>
        Assert.Equal("1 megabyte", ByteSize.FromMegabytes(1).ToFullWords());

    [Fact]
    public void ReturnsPluralMegabytes() =>
        Assert.Equal("10 megabytes", ByteSize.FromMegabytes(10).ToFullWords());

    [Fact]
    public void ReturnsSingularGigabyte() =>
        Assert.Equal("1 gigabyte", ByteSize.FromGigabytes(1).ToFullWords());

    [Fact]
    public void ReturnsPluralGigabytes() =>
        Assert.Equal("10 gigabytes", ByteSize.FromGigabytes(10).ToFullWords());

    [Fact]
    public void ReturnsSingularTerabyte() =>
        Assert.Equal("1 terabyte", ByteSize.FromTerabytes(1).ToFullWords());

    [Fact]
    public void ReturnsPluralTerabytes() =>
        Assert.Equal("10 terabytes", ByteSize.FromTerabytes(10).ToFullWords());

    [Theory]
    [InlineData(229376, "B", "229376 bytes")]
    [InlineData(229376, "# KB", "224 kilobytes")]
    public void ToFullWordsFormatted(double input, string format, string expectedValue) =>
        Assert.Equal(expectedValue, ByteSize.FromBytes(input).ToFullWords(format));

    [Fact]
    public void ToFullWordsHandlesIntegralCountsAboveIntMaxValue()
    {
        var english = CultureInfo.GetCultureInfo("en-US");

        Assert.Equal("2147483648 bytes", ByteSize.FromGigabytes(2).ToFullWords("B", english));
        Assert.Equal("2147483648 bits", ByteSize.FromMegabytes(256).ToFullWords("b", english));
        Assert.Equal(
            FormatterNumberForm.Default,
            ProfiledFormatter.DetectNumberForm(int.MinValue, FormatterNumberDetectorKind.Polish));
        Assert.Equal(
            FormatterNumberForm.Many,
            ProfiledFormatter.DetectNumberForm(int.MinValue, FormatterNumberDetectorKind.ArabicCardinal));
    }

    [Theory]
    [InlineData(1025, null, "1 kilobyte")]
    [InlineData(-1025, null, "-1 kilobyte")]
    [InlineData(1025, "KB", "1 kilobyte")]
    [InlineData(1500, "0 KB", "1 kilobyte")]
    [InlineData(1536, null, "1.5 kilobytes")]
    [InlineData(1536, "0.0 KB", "1.5 kilobytes")]
    [InlineData(2049, null, "2 kilobytes")]
    [InlineData(1048577, null, "1 megabyte")]
    [InlineData(1048575, null, "1 megabyte")]
    [InlineData(1, "0.0 B", "1.0 byte")]
    [InlineData(1, "P0 B", "P1 byte")]
    [InlineData(1, "P0B", "P1byte")]
    [InlineData(10, "0'.'0 B", "1.0 byte")]
    [InlineData(1, "'1'0 B", "11 bytes")]
    [InlineData(1, "\\10 B", "11 bytes")]
    [InlineData(1, "0'1' B", "11 bytes")]
    [InlineData(1, "'No. 2: '0 B", "No. 2: 1 byte")]
    [InlineData(1.0001, "'\\'0.0000 B", "\\1.0001 bytes")]
    [InlineData(1537, "'\\'0.0000 KB", "\\1.5010 kilobytes")]
    [InlineData(1, "v0 B", "v1 byte")]
    public void UnitAgreesWithTheDisplayedNumber(double bytes, string? format, string expected) =>
        Assert.Equal(expected, ByteSize.FromBytes(bytes).ToFullWords(format));

    [Fact]
    public void LiteralDigitsAreReadWithAnExplicitUnitSystem()
    {
        var culture = CultureInfo.GetCultureInfo("en-US");
        Assert.Equal("11 bytes", ByteSize.FromBytes(1).FormatFullWords(ByteSizeUnitSystem.DecimalSi, "'1'0", culture));
        Assert.Equal("11 bits", ByteSize.FromBits(1).FormatFullWords(ByteSizeUnitSystem.DecimalSi, "'1'0 b", culture));
    }

    [Fact]
    public void AttachedUnitDoesNotCreateAStandardFormat() =>
        Assert.Equal(1.06.ToString("E0''", CultureInfo.CurrentCulture) + "bytes", ByteSize.FromBytes(1.06).ToFullWords("E0B"));

    [Theory]
    [InlineData("E0 00")]
    [InlineData("E0")]
    [InlineData("'~'E0")]
    public void RemovedTextDoesNotCreateAStandardFormat(string format) =>
        Assert.Equal(1.06.ToString(format + " ", CultureInfo.CurrentCulture) + "bytes", ByteSize.FromBytes(1.06).ToFullWords(format + " B"));

    [Theory]
    [InlineData("0.0E+0 B", "1.0E-30 1E-30")]
    [InlineData("0.0 B", "0.0 0")]
    public void CountBelowDecimalPrecisionIsNotZero(string format, string expected) =>
        Assert.Equal(expected, ByteSize.FromBytes(1e-30).ToFullWords(format, new CultureInfo("en-BZ")));

    [Fact]
    public void LiteralDigitsDoNotChangeTheUnit()
    {
        Assert.Equal("1001 B", ByteSize.FromBytes(1).Format(ByteSizeUnitSystem.DecimalSi, "'100'0", CultureInfo.InvariantCulture));
        Assert.Equal("21023 KB", ByteSize.FromKilobytes(1023).ToString("'2'0", CultureInfo.InvariantCulture));
    }

    [Fact]
    public void ZeroWithALiteralDigitUsesTheDisplayedNumber() =>
        Assert.Equal("1 1", ByteSize.FromBytes(0).ToFullWords("'1'# B", new CultureInfo("en-BZ")));

    [Fact]
    public void DisplayedNumberKeepsItsSignForCustomFormatters() =>
        Assert.Equal("-1 -1", ByteSize.FromBytes(-1025).ToFullWords("0;-0", new CultureInfo("en-BZ")));
}