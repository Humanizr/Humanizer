namespace Humanizer.Tests.Localisation.kn;

[UseCulture("kn")]
public class KannadaDataUnitTests
{
    [Theory]
    [InlineData(0, "0 ಮೆಗಾಬೈಟ್")]
    [InlineData(0.5, "0.5 ಮೆಗಾಬೈಟ್")]
    [InlineData(1, "1 ಮೆಗಾಬೈಟ್")]
    [InlineData(1.5, "1.5 ಮೆಗಾಬೈಟ್ಗಳು")]
    [InlineData(2, "2 ಮೆಗಾಬೈಟ್ಗಳು")]
    public void ToFullWords_UsesTheFormOfThePluralCategory(double megabytes, string expected) =>
        Assert.Equal(expected, ByteSize.FromMegabytes(megabytes).ToFullWords("0.## MB"));
}