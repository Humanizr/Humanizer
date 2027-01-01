using System.ComponentModel.DataAnnotations;

[Flags]
public enum BitFieldEnumUnderTest : int
{
    [Display(Description = BitFlagEnumTestsResources.None)]
    NONE = 0,
    [Display(Description = BitFlagEnumTestsResources.MemberWithSingleWordDisplayAttribute)]
    RED = 1,
    [Display(Description = BitFlagEnumTestsResources.MemberWithMultipleWordDisplayAttribute)]
    DARK_GRAY = 2
}

[Flags]
public enum ShortBitFieldEnumUnderTest : short
{
    [Display(Description = BitFlagEnumTestsResources.MemberWithSingleWordDisplayAttribute)]
    RED = 1,
    [Display(Description = BitFlagEnumTestsResources.MemberWithMultipleWordDisplayAttribute)]
    DARK_GRAY = 2
}

[Flags]
public enum MixedMetadataBitFieldEnumUnderTest
{
    [Display(Description = "SpaceX")]
    AuthoredMetadata = 1,
    NameDerived = 2
}

[Flags]
public enum LargeBitFieldEnumUnderTest
{
    A = 1,
    B = 2,
    C = 4,
    D = 8,
    E = 16,
    F = 32,
    G = 64,
    H = 128,
    I = 256,
    J = 512,
    K = 1024,
    L = 2048
}

[Flags]
public enum CombinedBitFieldEnumUnderTest
{
    None = 0,
    Read = 1,
    Write = 2,
    ReadWrite = Read | Write,
    Delete = 4,
    WriteDelete = Write | Delete,
    Share = 8
}

#pragma warning disable CA1069 // Duplicate values verify that an aliased flag is listed once.
[Flags]
public enum AliasedBitFieldEnumUnderTest
{
    A = 1,
    B = 2,
    AlsoB = 2
}
#pragma warning restore CA1069

public class BitFlagEnumTestsResources
{
    public const string None = "None";
    public const string MemberWithSingleWordDisplayAttribute = "Red";
    public const string MemberWithMultipleWordDisplayAttribute = "Dark Gray";

    public const string ExpectedResultWhenBothValuesXored = "Red and Dark Gray";
}