[UseCulture("en")]
public class BitFieldEnumHumanizeTests
{
    [Fact]
    public void CanHumanizeSingleWordDescriptionAttribute() =>
        Assert.Equal(BitFlagEnumTestsResources.MemberWithSingleWordDisplayAttribute, BitFieldEnumUnderTest.RED.Humanize());

    [Fact]
    public void CanHumanizeMultipleWordDescriptionAttribute() =>
        Assert.Equal(BitFlagEnumTestsResources.MemberWithMultipleWordDisplayAttribute, BitFieldEnumUnderTest.DARK_GRAY.Humanize());

    [Fact]
    public void CanHumanizeMultipleValueBitFieldEnum()
    {
        var xoredBitFlag = BitFieldEnumUnderTest.RED | BitFieldEnumUnderTest.DARK_GRAY;
        Assert.Equal(BitFlagEnumTestsResources.ExpectedResultWhenBothValuesXored, xoredBitFlag.Humanize());
    }

    [Fact]
    public void CasingPreservesMetadataInCompositeBitFieldEnum()
    {
        var composite = MixedMetadataBitFieldEnumUnderTest.AuthoredMetadata | MixedMetadataBitFieldEnumUnderTest.NameDerived;

        Assert.Equal("SpaceX and Name Derived", composite.Humanize(LetterCasing.Title));
    }

    [Fact]
    public void HumanizeSourceAppliesToEachCompositeBitFieldValue()
    {
        var composite = MixedMetadataBitFieldEnumUnderTest.AuthoredMetadata | MixedMetadataBitFieldEnumUnderTest.NameDerived;

        Assert.Equal(
            "Authored Metadata and Name Derived",
            composite.Humanize(LetterCasing.Title, EnumHumanizeSource.EnumName));
        Assert.Equal(
            "SpaceX and Name Derived",
            composite.Humanize(LetterCasing.Title, EnumHumanizeSource.DisplayDescription));
    }

    [Fact]
    public void CanHumanizeShortSingleWordDescriptionAttribute() =>
        Assert.Equal(BitFlagEnumTestsResources.MemberWithSingleWordDisplayAttribute, ShortBitFieldEnumUnderTest.RED.Humanize());

    [Fact]
    public void CanHumanizeShortMultipleWordDescriptionAttribute() =>
        Assert.Equal(BitFlagEnumTestsResources.MemberWithMultipleWordDisplayAttribute, ShortBitFieldEnumUnderTest.DARK_GRAY.Humanize());

    [Fact]
    public void CanHumanizeShortMultipleValueBitFieldEnum()
    {
        var xoredBitFlag = ShortBitFieldEnumUnderTest.RED | ShortBitFieldEnumUnderTest.DARK_GRAY;
        Assert.Equal(BitFlagEnumTestsResources.ExpectedResultWhenBothValuesXored, xoredBitFlag.Humanize());
    }

    [Fact]
    public void CanHumanizeBitFieldEnumWithZeroValue() =>
        Assert.Equal(BitFlagEnumTestsResources.None, BitFieldEnumUnderTest.NONE.Humanize());

    [Theory]
    [InlineData(EnumHumanizeSource.Default)]
    [InlineData(EnumHumanizeSource.EnumName)]
    public void LargeBitFieldEnumListsFlagsInValueOrder(EnumHumanizeSource source) =>
        Assert.Equal(
            "A, B, C, D, E, F, G, H, I, J, K, and L",
            ((LargeBitFieldEnumUnderTest)0xFFF).Humanize(LetterCasing.Sentence, source));

    [Fact]
    public void BitFieldEnumListsAliasedValueOnce() =>
        Assert.Equal(
            "A and B",
            (AliasedBitFieldEnumUnderTest.A | AliasedBitFieldEnumUnderTest.B).Humanize());

    [Theory]
    [InlineData(CombinedBitFieldEnumUnderTest.ReadWrite, "Read write")]
    [InlineData(CombinedBitFieldEnumUnderTest.ReadWrite | CombinedBitFieldEnumUnderTest.Share, "Read write and Share")]
    [InlineData(CombinedBitFieldEnumUnderTest.Read | CombinedBitFieldEnumUnderTest.Share, "Read and Share")]
    [InlineData(CombinedBitFieldEnumUnderTest.Read | CombinedBitFieldEnumUnderTest.WriteDelete, "Read write and Write delete")]
    public void BitFieldEnumListsNamedCombinationWithoutItsParts(CombinedBitFieldEnumUnderTest input, string expected) =>
        Assert.Equal(expected, input.Humanize());

    [Fact]
    public void UnknownBitFieldValueHumanizesToEmptyString() =>
        Assert.Equal(string.Empty, ((BitFieldEnumUnderTest)4).Humanize());
}