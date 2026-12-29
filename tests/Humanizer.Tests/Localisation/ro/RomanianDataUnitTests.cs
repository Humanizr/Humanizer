namespace Humanizer.Tests.Localisation.ro;

[UseCulture("ro")]
public class RomanianDataUnitTests
{
    [Theory]
    [InlineData(0, "0 biți")]
    [InlineData(1, "1 kilobyte")]
    [InlineData(1.5, "1,5 kilobyți")]
    [InlineData(2, "2 kilobyți")]
    [InlineData(19, "19 kilobyți")]
    [InlineData(20, "20 de kilobyți")]
    [InlineData(20.5, "20,5 kilobyți")]
    [InlineData(101, "101 kilobyți")]
    [InlineData(120, "120 de kilobyți")]
    [InlineData(-21, "-21 de kilobyți")]
    public void ToFullWords_UsesTheRomanianForms(double kilobytes, string expected) =>
        Assert.Equal(expected, ByteSize.FromKilobytes(kilobytes).ToFullWords());

    [Theory]
    [InlineData("0 b", "8796093022208 biți")]
    [InlineData("0 B", "1099511627776 de byți")]
    [InlineData("0 MB", "1048576 de megabyți")]
    [InlineData("0 GB", "1024 de gigabyți")]
    [InlineData("0 TB", "1 terabyte")]
    public void ToFullWords_NamesEveryUnitInRomanian(string format, string expected) =>
        Assert.Equal(expected, ByteSize.FromTerabytes(1).ToFullWords(format));

    [Fact]
    public void HumanizeComposite_UsesTheRomanianForms() =>
        Assert.Equal(
            "1 megabyte 21 de kilobyți 5 byți",
            ByteSize.FromBytes(1024 * 1024 + 21 * 1024 + 5).HumanizeComposite(3, toWords: true));

    [Theory]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NaN)]
    [InlineData(double.MaxValue)]
    public void DataUnitHumanize_AcceptsCountsOutsideTheIntegerRange(double count) =>
        Assert.Equal("kilobyți", Configurator.GetFormatter(new("ro")).DataUnitHumanize(DataUnit.Kilobyte, count, toSymbol: false));

    [Fact]
    public void Humanize_KeepsTheSymbol() =>
        Assert.Equal("21 KB", ByteSize.FromKilobytes(21).Humanize());
}