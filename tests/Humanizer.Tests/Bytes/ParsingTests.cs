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
public class ParsingTests
{
    [Theory]
    [InlineData("1152921504606846976 B")]
    [InlineData("1125899906842624 KB")]
    [InlineData("1099511627776 MB")]
    [InlineData("1073741824 GB")]
    [InlineData("1048576 TB")]
    [InlineData("-1048577 TB")]
    public void TryParseRejectsValuesOutsideTheSupportedRange(string input)
    {
        Assert.False(ByteSize.TryParse(input, out var size));
        Assert.Equal(default, size);
        Assert.Throws<FormatException>(() => ByteSize.Parse(input));
    }

    [Theory]
    [InlineData("1048575 TB", 1048575)]
    [InlineData("-1048576 TB", -1048576)]
    public void TryParseAcceptsTheLargestSupportedValues(string input, double terabytes) =>
        Assert.Equal(ByteSize.FromTerabytes(terabytes), ByteSize.Parse(input));

    [Fact]
    public void Parse() =>
        Assert.Equal(ByteSize.FromKilobytes(1020), ByteSize.Parse("1020KB"));

    [Fact]
    public void TryParseReturnsFalseOnNullOrEmpty()
    {
        string? stringNull = null; // Get rid of redundant cast error
        Assert.False(ByteSize.TryParse(stringNull, out var result));
        Assert.Equal(default, result);

        Assert.False(ByteSize.TryParse(string.Empty, out result));
        Assert.Equal(default, result);

        Assert.False(ByteSize.TryParse(" \r\n\t", out result));
        Assert.Equal(default, result);

        Assert.False(ByteSize.TryParse(" \r\n\t".AsSpan(), out result));
        Assert.Equal(default, result);
    }

    [Fact]
    public void TryParse()
    {
        var resultBool = ByteSize.TryParse("1020KB", out var resultByteSize);
        Assert.True(resultBool);
        Assert.Equal(ByteSize.FromKilobytes(1020), resultByteSize);

        resultBool = ByteSize.TryParse("1020KB".AsSpan(), out resultByteSize);
        Assert.True(resultBool);
        Assert.Equal(ByteSize.FromKilobytes(1020), resultByteSize);
    }

    [Theory]
    [InlineData("ar")]
    [InlineData("fr-CH")]
    [InlineData("km")]
    [InlineData("ur-IN")]
    public void TryParseWithoutProviderUsesTheLocaleDecimalSeparator(string cultureName)
    {
        var culture = new CultureInfo(cultureName);
        CultureInfo.CurrentCulture = culture;

        Assert.True(ByteSize.TryParse("1.5 MB", out var withoutProvider));
        Assert.True(ByteSize.TryParse("1.5 MB", culture, out var withProvider));
        Assert.Equal(ByteSize.FromMegabytes(1.5), withoutProvider);
        Assert.Equal(withProvider, withoutProvider);
    }

    [Fact]
    public void TryParseWithoutProviderKeepsTheCustomNumberFormatOfEachCulture()
    {
        foreach (var negativeSign in new[] { "!", "~" })
        {
            var culture = new CultureInfo("ar");
            culture.NumberFormat.NegativeSign = negativeSign;

            foreach (var current in new[] { culture, CultureInfo.ReadOnly(culture) })
            {
                CultureInfo.CurrentCulture = current;

                Assert.True(ByteSize.TryParse(negativeSign + "1.5 MB", out var size));
                Assert.Equal(ByteSize.FromMegabytes(-1.5), size);
            }
        }
    }

    [Fact]
    public void TryParseReadsTheNumberThatToStringWritesInEveryCulture()
    {
        foreach (var culture in CultureInfo.GetCultures(CultureTypes.AllCultures))
        {
            foreach (var kilobytes in new[] { 5, -5, 1.5, -1.5 })
            {
                var size = ByteSize.FromKilobytes(kilobytes);
                var localized = size.ToString("KB", culture);
                var text = localized[..localized.LastIndexOf(' ')] + " KB"; // only the English symbols can be parsed

                Assert.True(ByteSize.TryParse(text, culture, out var parsed), $"{culture.Name}: {text}");
                Assert.Equal(size, parsed);
            }
        }
    }

    [Theory]
    [InlineData("2000.01KB", "")] // Invariant
    [InlineData("2,000.01KB", "")]
    [InlineData("+2000.01KB", "")]
    [InlineData("2000.01KB", "en")]
    [InlineData("2,000.01KB", "en")]
    [InlineData("+2000.01KB", "en")]
    [InlineData("2000,01KB", "de")]
    [InlineData("2.000,01KB", "de")]
    [InlineData("+2000,01KB", "de")]
    public void TryParseWithCultureInfo(string value, string cultureName)
    {
        var culture = new CultureInfo(cultureName);

        Assert.True(ByteSize.TryParse(value, culture, out var resultByteSize));
        Assert.Equal(ByteSize.FromKilobytes(2000.01), resultByteSize);
        Assert.Equal(resultByteSize, ByteSize.Parse(value, culture));

        Assert.True(ByteSize.TryParse(value.AsSpan(), culture, out resultByteSize));
        Assert.Equal(ByteSize.FromKilobytes(2000.01), resultByteSize);
        Assert.Equal(resultByteSize, ByteSize.Parse(value, culture));
    }

    [Fact]
    public void TryParseWithNumberFormatInfo()
    {
        var numberFormat = new NumberFormatInfo
        {
            NumberDecimalSeparator = "_",
            NumberGroupSeparator = ";",
            NegativeSign = "−", // proper minus, not hyphen-minus
        };

        var value = "−2;000_01KB";

        Assert.True(ByteSize.TryParse(value, numberFormat, out var resultByteSize));
        Assert.Equal(ByteSize.FromKilobytes(-2000.01), resultByteSize);
        Assert.Equal(resultByteSize, ByteSize.Parse(value, numberFormat));

        Assert.True(ByteSize.TryParse(value.AsSpan(), numberFormat, out resultByteSize));
        Assert.Equal(ByteSize.FromKilobytes(-2000.01), resultByteSize);
        Assert.Equal(resultByteSize, ByteSize.Parse(value, numberFormat));
    }

#if NET
    [Fact]
    public void TryParseAcceptsHyphenMinusWhenTheCultureUsesTheMinusSign()
    {
        // Swedish, Norwegian, Finnish and others use U+2212; double.Parse also accepts the keyboard hyphen there.
        var numberFormat = new NumberFormatInfo { NegativeSign = "\u2212" };

        foreach (var sign in new[] { "\u2212", "-" })
        {
            Assert.True(ByteSize.TryParse(sign + "1.5 KB", numberFormat, out var legacy));
            Assert.Equal(ByteSize.FromKilobytes(-1.5), legacy);

            Assert.True(ByteSize.TryParseWithUnitSystem(sign + "1.5 kB", ByteSizeUnitSystem.DecimalSi, numberFormat, out var si));
            Assert.Equal(-1500, si.Bytes);

            Assert.True(ByteSize.TryParseWithUnitSystem("15e" + sign + "1 kB", ByteSizeUnitSystem.DecimalSi, numberFormat, out var exponent));
            Assert.Equal(1500, exponent.Bytes);
        }
    }

    [Theory]
    [InlineData("5-KB")]
    [InlineData("5 -KB")]
    [InlineData("--5 KB")]
    [InlineData("- KB")]
    public void TryParseRejectsAMisplacedHyphen(string value)
    {
        var numberFormat = new NumberFormatInfo { NegativeSign = "\u2212" };

        Assert.False(ByteSize.TryParse(value, numberFormat, out _));
        Assert.False(ByteSize.TryParseWithUnitSystem(value, ByteSizeUnitSystem.DecimalSi, numberFormat, out _));
    }
#endif

    [Fact]
    public void TryParseWithArabicCulture()
    {
        var arabic = new CultureInfo("ar");

        Assert.True(ByteSize.TryParse("0 b", arabic, out var resultByteSize));
        Assert.Equal(ByteSize.FromBits(0), resultByteSize);

        Assert.True(ByteSize.TryParse("100KB", arabic, out resultByteSize));
        Assert.Equal(ByteSize.FromKilobytes(100), resultByteSize);

        Assert.True(ByteSize.TryParse("0 b".AsSpan(), arabic, out resultByteSize));
        Assert.Equal(ByteSize.FromBits(0), resultByteSize);
    }

    [Fact]
    public void ParseDecimalMegabytes() =>
        Assert.Equal(ByteSize.FromMegabytes(100.5), ByteSize.Parse("100.5MB"));

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    [InlineData("Unexpected Value")]
    [InlineData("1000")]
    [InlineData(" 1000 ")]
    [InlineData("KB")]
    [InlineData("1000.5b")] // Partial bits
    [InlineData("1000KBB")] // Bad suffix
    public void TryParseReturnsFalseOnBadValue(string input)
    {
        var resultBool = ByteSize.TryParse(input, out var resultByteSize);
        Assert.False(resultBool);
        Assert.Equal(new(), resultByteSize);

        resultBool = ByteSize.TryParse(input.AsSpan(), out resultByteSize);
        Assert.False(resultBool);
        Assert.Equal(new(), resultByteSize);

        Assert.Throws<FormatException>(() => ByteSize.Parse(input));
    }

    [Fact]
    public void TryParseWorksWithLotsOfSpaces() =>
        Assert.Equal(ByteSize.FromKilobytes(100), ByteSize.Parse(" 100 KB "));

    [Fact]
    public void ParseThrowsOnNull() =>
        Assert.Throws<ArgumentNullException>(() => ByteSize.Parse(null!));

    [Fact]
    public void ParseBits() =>
        Assert.Equal(ByteSize.FromBits(1), ByteSize.Parse("1b"));

    [Fact]
    public void ParseBytes() =>
        Assert.Equal(ByteSize.FromBytes(1), ByteSize.Parse("1B"));

    [Fact]
    public void ParseKilobytes() =>
        Assert.Equal(ByteSize.FromKilobytes(1020), ByteSize.Parse("1020KB"));

    [Fact]
    public void ParseMegabytes() =>
        Assert.Equal(ByteSize.FromMegabytes(1000), ByteSize.Parse("1000MB"));

    [Fact]
    public void ParseGigabytes() =>
        Assert.Equal(ByteSize.FromGigabytes(805), ByteSize.Parse("805GB"));

    [Fact]
    public void ParseTerabytes() =>
        Assert.Equal(ByteSize.FromTerabytes(100), ByteSize.Parse("100TB"));
}