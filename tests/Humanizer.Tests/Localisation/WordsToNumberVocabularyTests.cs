namespace Humanizer.Tests.Localisation;

public class WordsToNumberVocabularyTests
{
    [Theory]
    [InlineData("ar", "مئتان", 200)]
    [InlineData("ar", "ألفان", 2000)]
    [InlineData("ar", "تريليونان", 2_000_000_000_000)]
    [InlineData("cs", "dvě stě", 200)]
    [InlineData("el", "μηδέν", 0)]
    [InlineData("el", "δεκαπέντε", 15)]
    [InlineData("el", "τέσσερις χιλιάδες", 4000)]
    [InlineData("el", "μείον ένα", -1)]
    [InlineData("el", "δύο τετράκις εκατομμύρια", 2_000_000_000_000_000)]
    [InlineData("fil", "apat na daan", 400)]
    [InlineData("fr", "septante", 70)]
    [InlineData("fr-BE", "nonante-neuf", 99)]
    [InlineData("fr-CH", "octante et un", 81)]
    [InlineData("hy", "քսաներկու", 22)]
    [InlineData("ku", "سێزدە", 13)]
    [InlineData("lb", "siechzéng", 16)]
    [InlineData("lb", "eenavéierzeg", 41)]
    [InlineData("lb", "eenanzwanzeg", 21)]
    [InlineData("mt", "sitta u tmenin", 86)]
    [InlineData("mt", "ħdax-il elf", 11_000)]
    public void ToNumber(string cultureName, string words, long expected) =>
        Assert.Equal(expected, words.ToNumber(new CultureInfo(cultureName)));

    [Theory]
    [InlineData("ar")]
    [InlineData("cs")]
    [InlineData("el")]
    [InlineData("fil")]
    [InlineData("fr-BE")]
    [InlineData("fr-CH")]
    [InlineData("hy")]
    [InlineData("ku")]
    [InlineData("lb")]
    [InlineData("mt")]
    public void ToNumberReadsWhatToWordsWrites(string cultureName)
    {
        var culture = new CultureInfo(cultureName);

        for (var number = 0; number < 10_000; number++)
        {
            Assert.Equal(number, number.ToWords(culture).ToNumber(culture));
        }
    }
}