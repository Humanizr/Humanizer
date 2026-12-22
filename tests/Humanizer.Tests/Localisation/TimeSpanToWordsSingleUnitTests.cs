namespace Humanizer.Tests.Localisation;

[UseCulture("en-US")]
public class TimeSpanToWordsSingleUnitTests
{
    public static TheoryData<string, TimeUnit, string, bool> SingleUnitCases { get; } = new()
    {
        { "az", TimeUnit.Millisecond, "bir millisaniyə", true },
        { "az", TimeUnit.Second, "bir saniyə", true },
        { "az", TimeUnit.Minute, "bir dəqiqə", true },
        { "az", TimeUnit.Hour, "bir saat", true },
        { "az", TimeUnit.Day, "bir gün", true },
        { "az", TimeUnit.Week, "bir həftə", true },
        { "az", TimeUnit.Month, "bir ay", true },
        { "az", TimeUnit.Year, "bir il", true },
        { "cs", TimeUnit.Millisecond, "jedna milisekunda", true },
        { "cs", TimeUnit.Second, "jedna sekunda", true },
        { "cs", TimeUnit.Minute, "jedna minuta", true },
        { "cs", TimeUnit.Hour, "jedna hodina", true },
        { "cs", TimeUnit.Day, "jeden den", true },
        { "cs", TimeUnit.Week, "jeden týden", true },
        { "cs", TimeUnit.Month, "jeden měsíc", true },
        { "cs", TimeUnit.Year, "jeden rok", true },
        { "el", TimeUnit.Millisecond, "ένα χιλιοστό του δευτερολέπτου", true },
        { "el", TimeUnit.Second, "ένα δευτερόλεπτο", true },
        { "el", TimeUnit.Minute, "ένα λεπτό", true },
        { "el", TimeUnit.Hour, "μία ώρα", true },
        { "el", TimeUnit.Day, "μία μέρα", true },
        { "el", TimeUnit.Week, "μία βδομάδα", true },
        // Nominative citation uses μήνας / έτος. Numeric Humanize keeps μήνα / χρόνο.
        { "el", TimeUnit.Month, "ένας μήνας", true },
        { "el", TimeUnit.Year, "ένα έτος", true },
        { "hr", TimeUnit.Millisecond, "jedna milisekunda", true },
        { "hr", TimeUnit.Second, "jedna sekunda", true },
        { "hr", TimeUnit.Minute, "jedna minuta", true },
        { "hr", TimeUnit.Hour, "jedan sat", true },
        { "hr", TimeUnit.Day, "jedan dan", true },
        { "hr", TimeUnit.Week, "jedan tjedan", true },
        { "hr", TimeUnit.Month, "jedan mjesec", true },
        { "hr", TimeUnit.Year, "jedna godina", true },
        { "id", TimeUnit.Millisecond, "satu milidetik", false },
        { "id", TimeUnit.Second, "satu detik", false },
        { "id", TimeUnit.Minute, "satu menit", false },
        { "id", TimeUnit.Hour, "satu jam", false },
        { "id", TimeUnit.Day, "satu hari", false },
        { "id", TimeUnit.Week, "satu minggu", false },
        { "id", TimeUnit.Month, "satu bulan", false },
        { "id", TimeUnit.Year, "satu tahun", false },
        { "lv", TimeUnit.Millisecond, "viena milisekunde", true },
        { "lv", TimeUnit.Second, "viena sekunde", true },
        { "lv", TimeUnit.Minute, "viena minūte", true },
        { "lv", TimeUnit.Hour, "viena stunda", true },
        { "lv", TimeUnit.Day, "viena diena", true },
        { "lv", TimeUnit.Week, "viena nedēļa", true },
        { "lv", TimeUnit.Month, "viens mēnesis", true },
        { "lv", TimeUnit.Year, "viens gads", true },
        { "ms", TimeUnit.Millisecond, "satu milisaat", false },
        { "ms", TimeUnit.Second, "satu saat", false },
        { "ms", TimeUnit.Minute, "satu minit", false },
        { "ms", TimeUnit.Hour, "satu jam", false },
        { "ms", TimeUnit.Day, "satu hari", false },
        { "ms", TimeUnit.Week, "satu minggu", false },
        { "ms", TimeUnit.Month, "satu bulan", false },
        { "ms", TimeUnit.Year, "satu tahun", false },
        { "nl", TimeUnit.Millisecond, "een milliseconde", false },
        { "nl", TimeUnit.Second, "een seconde", false },
        { "nl", TimeUnit.Minute, "een minuut", false },
        { "nl", TimeUnit.Hour, "een uur", false },
        { "nl", TimeUnit.Day, "een dag", false },
        { "nl", TimeUnit.Week, "een week", false },
        { "nl", TimeUnit.Month, "een maand", false },
        { "nl", TimeUnit.Year, "een jaar", false },
        { "pl", TimeUnit.Millisecond, "jedna milisekunda", true },
        { "pl", TimeUnit.Second, "jedna sekunda", true },
        { "pl", TimeUnit.Minute, "jedna minuta", true },
        { "pl", TimeUnit.Hour, "jedna godzina", true },
        { "pl", TimeUnit.Day, "jeden dzień", true },
        { "pl", TimeUnit.Week, "jeden tydzień", true },
        { "pl", TimeUnit.Month, "jeden miesiąc", true },
        { "pl", TimeUnit.Year, "jeden rok", true },
        { "sk", TimeUnit.Millisecond, "jedna milisekunda", true },
        { "sk", TimeUnit.Second, "jedna sekunda", true },
        { "sk", TimeUnit.Minute, "jedna minúta", true },
        { "sk", TimeUnit.Hour, "jedna hodina", true },
        { "sk", TimeUnit.Day, "jeden deň", true },
        { "sk", TimeUnit.Week, "jeden týždeň", true },
        { "sk", TimeUnit.Month, "jeden mesiac", true },
        { "sk", TimeUnit.Year, "jeden rok", true },
        { "sl", TimeUnit.Millisecond, "ena milisekunda", true },
        { "sl", TimeUnit.Second, "ena sekunda", true },
        { "sl", TimeUnit.Minute, "ena minuta", true },
        { "sl", TimeUnit.Hour, "ena ura", true },
        { "sl", TimeUnit.Day, "en dan", true },
        { "sl", TimeUnit.Week, "en teden", true },
        { "sl", TimeUnit.Month, "en mesec", true },
        { "sl", TimeUnit.Year, "eno leto", true },
        { "sr", TimeUnit.Millisecond, "једна милисекунда", true },
        { "sr", TimeUnit.Second, "једна секунда", true },
        { "sr", TimeUnit.Minute, "један минут", true },
        { "sr", TimeUnit.Hour, "један сат", true },
        { "sr", TimeUnit.Day, "један дан", true },
        { "sr", TimeUnit.Week, "једна недеља", true },
        { "sr", TimeUnit.Month, "један месец", true },
        { "sr", TimeUnit.Year, "једна година", true },
        { "sr-Latn", TimeUnit.Millisecond, "jedna milisekunda", true },
        { "sr-Latn", TimeUnit.Second, "jedna sekunda", true },
        { "sr-Latn", TimeUnit.Minute, "jedan minut", true },
        { "sr-Latn", TimeUnit.Hour, "jedan sat", true },
        { "sr-Latn", TimeUnit.Day, "jedan dan", true },
        { "sr-Latn", TimeUnit.Week, "jedna nedelja", true },
        { "sr-Latn", TimeUnit.Month, "jedan mesec", true },
        { "sr-Latn", TimeUnit.Year, "jedna godina", true },
        { "sv", TimeUnit.Millisecond, "en millisekund", true },
        { "sv", TimeUnit.Second, "en sekund", true },
        { "sv", TimeUnit.Minute, "en minut", true },
        { "sv", TimeUnit.Hour, "en timme", true },
        { "sv", TimeUnit.Day, "en dag", true },
        { "sv", TimeUnit.Week, "en vecka", true },
        { "sv", TimeUnit.Month, "en månad", true },
        { "sv", TimeUnit.Year, "ett år", true },
        { "th", TimeUnit.Millisecond, "หนึ่ง มิลลิวินาที", false },
        { "th", TimeUnit.Second, "หนึ่ง วินาที", false },
        { "th", TimeUnit.Minute, "หนึ่ง นาที", false },
        { "th", TimeUnit.Hour, "หนึ่ง ชั่วโมง", false },
        { "th", TimeUnit.Day, "หนึ่ง วัน", false },
        { "th", TimeUnit.Week, "หนึ่ง สัปดาห์", false },
        { "th", TimeUnit.Month, "หนึ่ง เดือน", false },
        { "th", TimeUnit.Year, "หนึ่ง ปี", false },
        { "uz-Cyrl-UZ", TimeUnit.Millisecond, "бир миллисекунд", true },
        { "uz-Cyrl-UZ", TimeUnit.Second, "бир сония", true },
        { "uz-Cyrl-UZ", TimeUnit.Minute, "бир дақиқа", true },
        { "uz-Cyrl-UZ", TimeUnit.Hour, "бир соат", true },
        { "uz-Cyrl-UZ", TimeUnit.Day, "бир кун", true },
        { "uz-Cyrl-UZ", TimeUnit.Week, "бир ҳафта", true },
        { "uz-Cyrl-UZ", TimeUnit.Month, "бир ой", true },
        { "uz-Cyrl-UZ", TimeUnit.Year, "бир йил", true },
        { "uz-Latn-UZ", TimeUnit.Millisecond, "bir millisekund", true },
        { "uz-Latn-UZ", TimeUnit.Second, "bir sekund", true },
        { "uz-Latn-UZ", TimeUnit.Minute, "bir minut", true },
        { "uz-Latn-UZ", TimeUnit.Hour, "bir soat", true },
        { "uz-Latn-UZ", TimeUnit.Day, "bir kun", true },
        { "uz-Latn-UZ", TimeUnit.Week, "bir hafta", true },
        { "uz-Latn-UZ", TimeUnit.Month, "bir oy", true },
        { "uz-Latn-UZ", TimeUnit.Year, "bir yil", true },
        { "zh-CN", TimeUnit.Millisecond, "一 毫秒", false },
        { "zh-CN", TimeUnit.Second, "一 秒", false },
        { "zh-CN", TimeUnit.Minute, "一 分", false },
        { "zh-CN", TimeUnit.Hour, "一 小时", false },
        { "zh-CN", TimeUnit.Day, "一 天", false },
        { "zh-CN", TimeUnit.Week, "一 周", false },
        { "zh-CN", TimeUnit.Month, "一 个月", false },
        { "zh-CN", TimeUnit.Year, "一 年", false },
        { "zh-Hans", TimeUnit.Millisecond, "一 毫秒", false },
        { "zh-Hans", TimeUnit.Second, "一 秒", false },
        { "zh-Hans", TimeUnit.Minute, "一 分", false },
        { "zh-Hans", TimeUnit.Hour, "一 小时", false },
        { "zh-Hans", TimeUnit.Day, "一 天", false },
        { "zh-Hans", TimeUnit.Week, "一 周", false },
        { "zh-Hans", TimeUnit.Month, "一 个月", false },
        { "zh-Hans", TimeUnit.Year, "一 年", false },
        { "zh-Hant", TimeUnit.Millisecond, "一 毫秒", false },
        { "zh-Hant", TimeUnit.Second, "一 秒", false },
        { "zh-Hant", TimeUnit.Minute, "一 分", false },
        { "zh-Hant", TimeUnit.Hour, "一 小時", false },
        { "zh-Hant", TimeUnit.Day, "一 天", false },
        { "zh-Hant", TimeUnit.Week, "一 週", false },
        { "zh-Hant", TimeUnit.Month, "一 個月", false },
        { "zh-Hant", TimeUnit.Year, "一 年", false },
    };

    [Theory]
    [MemberData(nameof(SingleUnitCases))]
    public void SingleUnitToWordsUsesLocalePhrase(
        string cultureName,
        TimeUnit unit,
        string expected,
        bool matchesNominativeCitation)
    {
        var culture = new CultureInfo(cultureName);
        var formatter = Configurator.Formatters.ResolveForCulture(culture);

        Assert.Equal(expected, formatter.TimeSpanHumanize(unit, 1, toWords: true));
        Assert.Equal(expected, HumanizeSingleUnit(culture, unit));
        Assert.False(expected.Equals("one", StringComparison.Ordinal) || expected.StartsWith("one ", StringComparison.Ordinal));

        if (!matchesNominativeCitation)
            return;

        Assert.Equal(expected, HumanizeSingleUnitWithCase(culture, unit));
    }

    [Theory]
    [InlineData("id", "dua jam")]
    [InlineData("ms", "dua jam")]
    [InlineData("nl", "twee uur")]
    [InlineData("th", "สอง ชั่วโมง")]
    [InlineData("zh-CN", "二 小时")]
    [InlineData("zh-Hans", "二 小时")]
    [InlineData("zh-Hant", "二 小時")]
    public void TwoHoursToWordsKeepsLocaleNumberAndUnit(string cultureName, string expected)
    {
        var culture = new CultureInfo(cultureName);

        Assert.Equal(expected, TimeSpan.FromHours(2).Humanize(toWords: true, culture: culture));
    }

    [Fact]
    public void GreekNumericDurationKeepsAccusativeLexeme()
    {
        var culture = new CultureInfo("el");

        Assert.Equal("1 μήνα", TimeSpan.FromDays(31).Humanize(culture: culture, maxUnit: TimeUnit.Month));
        Assert.Equal("ένας μήνας", TimeSpan.FromDays(31).Humanize(toWords: true, culture: culture, maxUnit: TimeUnit.Month));
        Assert.Equal("1 χρόνο", TimeSpan.FromDays(366).Humanize(culture: culture, maxUnit: TimeUnit.Year));
        Assert.Equal("ένα έτος", TimeSpan.FromDays(366).Humanize(toWords: true, culture: culture, maxUnit: TimeUnit.Year));
    }

    static string HumanizeSingleUnit(CultureInfo culture, TimeUnit unit)
    {
        var (span, maxUnit) = CreateSingleUnit(unit);
        return span.Humanize(culture: culture, toWords: true, maxUnit: maxUnit);
    }

    static string HumanizeSingleUnitWithCase(CultureInfo culture, TimeUnit unit)
    {
        var (span, maxUnit) = CreateSingleUnit(unit);
        return span.HumanizeWithCase(GrammaticalCase.Nominative, culture: culture, maxUnit: maxUnit);
    }

    static (TimeSpan Span, TimeUnit MaxUnit) CreateSingleUnit(TimeUnit unit) =>
        unit switch
        {
            TimeUnit.Millisecond => (TimeSpan.FromMilliseconds(1), TimeUnit.Week),
            TimeUnit.Second => (TimeSpan.FromSeconds(1), TimeUnit.Week),
            TimeUnit.Minute => (TimeSpan.FromMinutes(1), TimeUnit.Week),
            TimeUnit.Hour => (TimeSpan.FromHours(1), TimeUnit.Week),
            TimeUnit.Day => (TimeSpan.FromDays(1), TimeUnit.Week),
            TimeUnit.Week => (TimeSpan.FromDays(7), TimeUnit.Week),
            TimeUnit.Month => (TimeSpan.FromDays(31), TimeUnit.Month),
            TimeUnit.Year => (TimeSpan.FromDays(366), TimeUnit.Year),
            _ => throw new ArgumentOutOfRangeException(nameof(unit), unit, "Unsupported time unit.")
        };
}