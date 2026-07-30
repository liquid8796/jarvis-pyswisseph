namespace VedicAstro.Core.Reference;

using VedicAstro.Core.Domain;

/// <summary>
/// Canonical Jyotish reference data: names (Vietnamese + Sanskrit), rulerships,
/// dignities, friendships, dasha years and combustion orbs.
/// Array indexes follow the corresponding enum ordinals.
/// </summary>
public static class VedicNames
{
    // ----- Planets (index = Planet enum) -----

    public static readonly string[] PlanetVn =
        ["Mặt Trời", "Mặt Trăng", "Sao Hỏa", "Sao Thủy", "Sao Mộc", "Sao Kim", "Sao Thổ", "La Hầu", "Kế Đô"];

    public static readonly string[] PlanetSanskrit =
        ["Surya", "Chandra", "Mangala", "Budha", "Guru", "Shukra", "Shani", "Rahu", "Ketu"];

    public static readonly string[] PlanetAbbrev =
        ["Su", "Mo", "Ma", "Me", "Ju", "Ve", "Sa", "Ra", "Ke"];

    public static string NameOf(Planet p) => $"{PlanetVn[(int)p]} ({PlanetSanskrit[(int)p]})";

    // ----- Signs (index = ZodiacSign enum) -----

    public static readonly string[] SignVn =
        ["Bạch Dương", "Kim Ngưu", "Song Tử", "Cự Giải", "Sư Tử", "Xử Nữ",
         "Thiên Bình", "Thiên Yết", "Nhân Mã", "Ma Kết", "Bảo Bình", "Song Ngư"];

    public static readonly string[] SignSanskrit =
        ["Mesha", "Vrishabha", "Mithuna", "Karka", "Simha", "Kanya",
         "Tula", "Vrischika", "Dhanu", "Makara", "Kumbha", "Meena"];

    public static readonly string[] SignAbbrev =
        ["Ar", "Ta", "Ge", "Cn", "Le", "Vi", "Li", "Sc", "Sg", "Cp", "Aq", "Pi"];

    public static string NameOf(ZodiacSign s) => $"{SignVn[(int)s]} ({SignSanskrit[(int)s]})";

    /// <summary>Sign lords (index = ZodiacSign).</summary>
    public static readonly Planet[] SignLords =
        [Planet.Mars, Planet.Venus, Planet.Mercury, Planet.Moon, Planet.Sun, Planet.Mercury,
         Planet.Venus, Planet.Mars, Planet.Jupiter, Planet.Saturn, Planet.Saturn, Planet.Jupiter];

    // ----- Nakshatras (index 0 = Ashwini) -----

    public static readonly string[] Nakshatras =
        ["Ashwini", "Bharani", "Krittika", "Rohini", "Mrigashira", "Ardra", "Punarvasu", "Pushya", "Ashlesha",
         "Magha", "Purva Phalguni", "Uttara Phalguni", "Hasta", "Chitra", "Swati", "Vishakha", "Anuradha", "Jyeshtha",
         "Mula", "Purva Ashadha", "Uttara Ashadha", "Shravana", "Dhanishta", "Shatabhisha",
         "Purva Bhadrapada", "Uttara Bhadrapada", "Revati"];

    /// <summary>Vimshottari lord cycle: applies to nakshatra index % 9.</summary>
    public static readonly Planet[] NakshatraLordCycle =
        [Planet.Ketu, Planet.Venus, Planet.Sun, Planet.Moon, Planet.Mars,
         Planet.Rahu, Planet.Jupiter, Planet.Saturn, Planet.Mercury];

    public static Planet LordOfNakshatra(int nakshatraIndex) => NakshatraLordCycle[nakshatraIndex % 9];

    // ----- Panchanga -----

    /// <summary>15 tithi names within a paksha (index 0 = Pratipada; index 14 is Purnima or Amavasya).</summary>
    public static readonly string[] TithiNames =
        ["Pratipada", "Dvitiya", "Tritiya", "Chaturthi", "Panchami", "Shashthi", "Saptami",
         "Ashtami", "Navami", "Dashami", "Ekadashi", "Dvadashi", "Trayodashi", "Chaturdashi", ""];

    public static readonly string[] VaraNames =
        ["Chủ Nhật (Ravivara)", "Thứ Hai (Somavara)", "Thứ Ba (Mangalavara)", "Thứ Tư (Budhavara)",
         "Thứ Năm (Guruvara)", "Thứ Sáu (Shukravara)", "Thứ Bảy (Shanivara)"];

    public static readonly string[] YogaNames =
        ["Vishkambha", "Priti", "Ayushman", "Saubhagya", "Shobhana", "Atiganda", "Sukarman", "Dhriti", "Shula",
         "Ganda", "Vriddhi", "Dhruva", "Vyaghata", "Harshana", "Vajra", "Siddhi", "Vyatipata", "Variyana",
         "Parigha", "Shiva", "Siddha", "Sadhya", "Shubha", "Shukla", "Brahma", "Indra", "Vaidhriti"];

    public static readonly string[] MovableKaranas =
        ["Bava", "Balava", "Kaulava", "Taitila", "Garaja", "Vanija", "Vishti"];

    /// <summary>Karana name for half-tithi index 0..59.</summary>
    public static string KaranaName(int karanaIndex) => karanaIndex switch
    {
        0 => "Kimstughna",
        57 => "Shakuni",
        58 => "Chatushpada",
        59 => "Naga",
        _ => MovableKaranas[(karanaIndex - 1) % 7]
    };

    // ----- Vimshottari -----

    /// <summary>Dasha years per lord, in Vimshottari sequence order.</summary>
    public static readonly (Planet Lord, int Years)[] VimshottariSequence =
        [(Planet.Ketu, 7), (Planet.Venus, 20), (Planet.Sun, 6), (Planet.Moon, 10), (Planet.Mars, 7),
         (Planet.Rahu, 18), (Planet.Jupiter, 16), (Planet.Saturn, 19), (Planet.Mercury, 17)];

    public const int VimshottariTotalYears = 120;

    // ----- Dignity data -----

    /// <summary>Exaltation sign and deep-exaltation degree; null for nodes.</summary>
    public static readonly IReadOnlyDictionary<Planet, (ZodiacSign Sign, double Degree)> Exaltation =
        new Dictionary<Planet, (ZodiacSign, double)>
        {
            [Planet.Sun] = (ZodiacSign.Aries, 10),
            [Planet.Moon] = (ZodiacSign.Taurus, 3),
            [Planet.Mars] = (ZodiacSign.Capricorn, 28),
            [Planet.Mercury] = (ZodiacSign.Virgo, 15),
            [Planet.Jupiter] = (ZodiacSign.Cancer, 5),
            [Planet.Venus] = (ZodiacSign.Pisces, 27),
            [Planet.Saturn] = (ZodiacSign.Libra, 20),
        };

    /// <summary>Moolatrikona sign with degree range [From, To).</summary>
    public static readonly IReadOnlyDictionary<Planet, (ZodiacSign Sign, double From, double To)> Moolatrikona =
        new Dictionary<Planet, (ZodiacSign, double, double)>
        {
            [Planet.Sun] = (ZodiacSign.Leo, 0, 20),
            [Planet.Moon] = (ZodiacSign.Taurus, 4, 30),
            [Planet.Mars] = (ZodiacSign.Aries, 0, 12),
            [Planet.Mercury] = (ZodiacSign.Virgo, 16, 20),
            [Planet.Jupiter] = (ZodiacSign.Sagittarius, 0, 10),
            [Planet.Venus] = (ZodiacSign.Libra, 0, 15),
            [Planet.Saturn] = (ZodiacSign.Aquarius, 0, 20),
        };

    public static readonly IReadOnlyDictionary<Planet, ZodiacSign[]> OwnSigns =
        new Dictionary<Planet, ZodiacSign[]>
        {
            [Planet.Sun] = [ZodiacSign.Leo],
            [Planet.Moon] = [ZodiacSign.Cancer],
            [Planet.Mars] = [ZodiacSign.Aries, ZodiacSign.Scorpio],
            [Planet.Mercury] = [ZodiacSign.Gemini, ZodiacSign.Virgo],
            [Planet.Jupiter] = [ZodiacSign.Sagittarius, ZodiacSign.Pisces],
            [Planet.Venus] = [ZodiacSign.Taurus, ZodiacSign.Libra],
            [Planet.Saturn] = [ZodiacSign.Capricorn, ZodiacSign.Aquarius],
        };

    /// <summary>Natural (naisargika) friends per planet.</summary>
    public static readonly IReadOnlyDictionary<Planet, Planet[]> NaturalFriends =
        new Dictionary<Planet, Planet[]>
        {
            [Planet.Sun] = [Planet.Moon, Planet.Mars, Planet.Jupiter],
            [Planet.Moon] = [Planet.Sun, Planet.Mercury],
            [Planet.Mars] = [Planet.Sun, Planet.Moon, Planet.Jupiter],
            [Planet.Mercury] = [Planet.Sun, Planet.Venus],
            [Planet.Jupiter] = [Planet.Sun, Planet.Moon, Planet.Mars],
            [Planet.Venus] = [Planet.Mercury, Planet.Saturn],
            [Planet.Saturn] = [Planet.Mercury, Planet.Venus],
        };

    /// <summary>Natural (naisargika) enemies per planet.</summary>
    public static readonly IReadOnlyDictionary<Planet, Planet[]> NaturalEnemies =
        new Dictionary<Planet, Planet[]>
        {
            [Planet.Sun] = [Planet.Venus, Planet.Saturn],
            [Planet.Moon] = [],
            [Planet.Mars] = [Planet.Mercury],
            [Planet.Mercury] = [Planet.Moon],
            [Planet.Jupiter] = [Planet.Mercury, Planet.Venus],
            [Planet.Venus] = [Planet.Sun, Planet.Moon],
            [Planet.Saturn] = [Planet.Sun, Planet.Moon, Planet.Mars],
        };

    /// <summary>Combustion orb in degrees (direct motion, retrograde motion).</summary>
    public static readonly IReadOnlyDictionary<Planet, (double Direct, double Retro)> CombustionOrbs =
        new Dictionary<Planet, (double, double)>
        {
            [Planet.Moon] = (12, 12),
            [Planet.Mars] = (17, 17),
            [Planet.Mercury] = (14, 12),
            [Planet.Jupiter] = (11, 11),
            [Planet.Venus] = (10, 8),
            [Planet.Saturn] = (15, 15),
        };

    // ----- Vargas -----

    public static readonly IReadOnlyDictionary<VargaType, string> VargaNames =
        new Dictionary<VargaType, string>
        {
            [VargaType.D1] = "Rasi (thân thể, tổng quan cuộc đời)",
            [VargaType.D2] = "Hora (tài sản)",
            [VargaType.D3] = "Drekkana (anh chị em, can đảm)",
            [VargaType.D4] = "Chaturthamsa (nhà cửa, may mắn)",
            [VargaType.D7] = "Saptamsa (con cái)",
            [VargaType.D9] = "Navamsa (hôn nhân, dharma, sức mạnh nội tại)",
            [VargaType.D10] = "Dasamsa (sự nghiệp)",
            [VargaType.D12] = "Dvadasamsa (cha mẹ)",
            [VargaType.D16] = "Shodasamsa (xe cộ, tiện nghi)",
            [VargaType.D20] = "Vimsamsa (tâm linh)",
            [VargaType.D24] = "Chaturvimsamsa (học vấn)",
            [VargaType.D27] = "Bhamsa (sức mạnh, điểm yếu)",
            [VargaType.D30] = "Trimsamsa (tai ương, thử thách)",
            [VargaType.D40] = "Khavedamsa (phúc họa từ mẹ)",
            [VargaType.D45] = "Akshavedamsa (phúc họa từ cha)",
            [VargaType.D60] = "Shashtiamsa (nghiệp quá khứ)",
        };

    public static readonly string[] AyanamsaNames =
        ["Lahiri (Chitrapaksha)", "B.V. Raman", "Krishnamurti (KP)", "True Chitrapaksha"];

    public static readonly string[] DignityVn =
        ["—", "Vượng địa (Exalted)", "Moolatrikona", "Tại bản cung (Own)", "Cung bạn (Friend)",
         "Cung trung tính (Neutral)", "Cung địch (Enemy)", "Hãm địa (Debilitated)"];
}
