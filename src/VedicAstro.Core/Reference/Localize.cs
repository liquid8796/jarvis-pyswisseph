using VedicAstro.Core.Domain;

namespace VedicAstro.Core.Reference;

/// <summary>
/// Language-aware display names. The domain model stores only indices/enums;
/// every user-facing string is resolved here at render/export time so the
/// whole result can be re-rendered in another language without recomputation.
/// </summary>
public static class Localize
{
    public const string ToolName = "Jarvis Pyswisseph";

    private static readonly string[] PlanetEn =
        ["Sun", "Moon", "Mars", "Mercury", "Jupiter", "Venus", "Saturn", "Rahu", "Ketu"];

    private static readonly string[] SignEn =
        ["Aries", "Taurus", "Gemini", "Cancer", "Leo", "Virgo",
         "Libra", "Scorpio", "Sagittarius", "Capricorn", "Aquarius", "Pisces"];

    private static readonly string[] DignityEn =
        ["—", "Exalted", "Moolatrikona", "Own Sign", "Friendly Sign", "Neutral Sign", "Enemy Sign", "Debilitated"];

    private static readonly string[] VaraEn =
        ["Sunday (Ravivara)", "Monday (Somavara)", "Tuesday (Mangalavara)", "Wednesday (Budhavara)",
         "Thursday (Guruvara)", "Friday (Shukravara)", "Saturday (Shanivara)"];

    private static readonly IReadOnlyDictionary<VargaType, string> VargaEn =
        new Dictionary<VargaType, string>
        {
            [VargaType.D1] = "Rasi (body, life overview)",
            [VargaType.D2] = "Hora (wealth)",
            [VargaType.D3] = "Drekkana (siblings, courage)",
            [VargaType.D4] = "Chaturthamsa (home, fortune)",
            [VargaType.D7] = "Saptamsa (children)",
            [VargaType.D9] = "Navamsa (marriage, dharma, inner strength)",
            [VargaType.D10] = "Dasamsa (career)",
            [VargaType.D12] = "Dvadasamsa (parents)",
            [VargaType.D16] = "Shodasamsa (vehicles, comforts)",
            [VargaType.D20] = "Vimsamsa (spirituality)",
            [VargaType.D24] = "Chaturvimsamsa (education)",
            [VargaType.D27] = "Bhamsa (strengths and weaknesses)",
            [VargaType.D30] = "Trimsamsa (misfortunes, trials)",
            [VargaType.D40] = "Khavedamsa (maternal legacy)",
            [VargaType.D45] = "Akshavedamsa (paternal legacy)",
            [VargaType.D60] = "Shashtiamsa (past-life karma)",
        };

    public static string Planet(Planet p, AppLanguage lang) => lang == AppLanguage.Vi
        ? $"{VedicNames.PlanetVn[(int)p]} ({VedicNames.PlanetSanskrit[(int)p]})"
        : PlanetEn[(int)p] == VedicNames.PlanetSanskrit[(int)p]
            ? PlanetEn[(int)p]
            : $"{PlanetEn[(int)p]} ({VedicNames.PlanetSanskrit[(int)p]})";

    public static string Sign(ZodiacSign s, AppLanguage lang) => lang == AppLanguage.Vi
        ? $"{VedicNames.SignVn[(int)s]} ({VedicNames.SignSanskrit[(int)s]})"
        : $"{SignEn[(int)s]} ({VedicNames.SignSanskrit[(int)s]})";

    public static string SignShort(ZodiacSign s, AppLanguage lang) =>
        lang == AppLanguage.Vi ? VedicNames.SignVn[(int)s] : SignEn[(int)s];

    public static string Dignity(Dignity d, AppLanguage lang) =>
        lang == AppLanguage.Vi ? VedicNames.DignityVn[(int)d] : DignityEn[(int)d];

    public static string Vara(int varaIndex, AppLanguage lang) =>
        lang == AppLanguage.Vi ? VedicNames.VaraNames[varaIndex] : VaraEn[varaIndex];

    public static string Varga(VargaType v, AppLanguage lang) =>
        lang == AppLanguage.Vi ? VedicNames.VargaNames[v] : VargaEn[v];

    /// <summary>Tithi display name from its 1..30 number.</summary>
    public static string Tithi(int tithiNumber, AppLanguage lang)
    {
        var index = tithiNumber - 1;
        return (index % 15, index) switch
        {
            (14, 14) => lang == AppLanguage.Vi ? "Purnima (rằm)" : "Purnima (full moon)",
            (14, 29) => lang == AppLanguage.Vi ? "Amavasya (không trăng)" : "Amavasya (new moon)",
            var (i, _) => VedicNames.TithiNames[i]
        };
    }

    public static string Paksha(bool isShukla, AppLanguage lang) => (isShukla, lang) switch
    {
        (true, AppLanguage.Vi) => "Shukla (trăng tròn dần)",
        (false, AppLanguage.Vi) => "Krishna (trăng khuyết dần)",
        (true, _) => "Shukla (waxing)",
        (false, _) => "Krishna (waning)",
    };

    public static string NodeTypeName(NodeType n, AppLanguage lang) => (n, lang) switch
    {
        (NodeType.Mean, AppLanguage.Vi) => "Mean (trung bình)",
        (NodeType.True, AppLanguage.Vi) => "True (thực)",
        (NodeType.Mean, _) => "Mean node",
        _ => "True node",
    };

    public static string DashaLevelName(int level) =>
        level switch { 1 => "Mahadasha", 2 => "Antardasha", _ => "Pratyantardasha" };

    /// <summary>Formats the dasha balance at birth, e.g. "Ketu: 4 năm 5 tháng 10 ngày".</summary>
    public static string Balance(Planet lord, double years, AppLanguage lang)
    {
        var y = (int)years;
        var monthsTotal = (years - y) * 12.0;
        var m = (int)monthsTotal;
        var d = (int)Math.Round((monthsTotal - m) * 30.0);
        return lang == AppLanguage.Vi
            ? $"{Planet(lord, lang)}: {y} năm {m} tháng {d} ngày"
            : $"{Planet(lord, lang)}: {y}y {m}m {d}d";
    }
}
