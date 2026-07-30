namespace VedicAstro.Core.Domain;

/// <summary>The nine grahas of Jyotish, in conventional order.</summary>
public enum Planet
{
    Sun,
    Moon,
    Mars,
    Mercury,
    Jupiter,
    Venus,
    Saturn,
    Rahu,
    Ketu
}

/// <summary>Sidereal zodiac signs (rasis). Ordinal value = sign index 0..11 starting at Aries.</summary>
public enum ZodiacSign
{
    Aries,
    Taurus,
    Gemini,
    Cancer,
    Leo,
    Virgo,
    Libra,
    Scorpio,
    Sagittarius,
    Capricorn,
    Aquarius,
    Pisces
}

/// <summary>Planetary dignity in a sign, from strongest to weakest.</summary>
public enum Dignity
{
    /// <summary>Not applicable (Rahu/Ketu have no classical dignity scheme).</summary>
    None,
    Exalted,
    Moolatrikona,
    OwnSign,
    Friend,
    Neutral,
    Enemy,
    Debilitated
}

/// <summary>Supported ayanamsa (sidereal zero point) systems.</summary>
public enum AyanamsaType
{
    Lahiri,
    Raman,
    Krishnamurti,
    TrueChitrapaksha
}

/// <summary>Lunar node calculation mode.</summary>
public enum NodeType
{
    Mean,
    True
}

/// <summary>Display language for every user-facing string (UI and exports).</summary>
public enum AppLanguage
{
    Vi,
    En
}

/// <summary>
/// Divisional charts (vargas). The numeric value is the divisor of the sign
/// used by the standard Parashara mapping.
/// </summary>
public enum VargaType
{
    D1 = 1,
    D2 = 2,
    D3 = 3,
    D4 = 4,
    D7 = 7,
    D9 = 9,
    D10 = 10,
    D12 = 12,
    D16 = 16,
    D20 = 20,
    D24 = 24,
    D27 = 27,
    D30 = 30,
    D40 = 40,
    D45 = 45,
    D60 = 60
}
