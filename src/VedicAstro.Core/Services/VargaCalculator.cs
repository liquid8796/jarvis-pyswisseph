using VedicAstro.Core.Abstractions;
using VedicAstro.Core.Domain;
using VedicAstro.Core.Reference;

namespace VedicAstro.Core.Services;

/// <summary>
/// Standard Parashara divisional-chart (varga) mapping.
/// Sign indexes are 0-based (Aries = 0). "Odd sign" means the 1st/3rd/5th… sign,
/// i.e. an even 0-based index.
/// </summary>
public sealed class VargaCalculator : IVargaCalculator
{
    public ZodiacSign GetVargaSign(double siderealLongitude, VargaType varga)
    {
        var lon = AngleUtil.Normalize360(siderealLongitude);
        var sign = (int)(lon / 30.0);          // 0..11
        var deg = lon % 30.0;                  // degree within sign
        var isOddSign = sign % 2 == 0;         // Aries, Gemini, Leo…

        int result = varga switch
        {
            VargaType.D1 => sign,
            VargaType.D2 => HoraSign(isOddSign, deg),
            VargaType.D3 => sign + 4 * Part(deg, 3),
            VargaType.D4 => sign + 3 * Part(deg, 4),
            VargaType.D7 => sign + (isOddSign ? 0 : 6) + Part(deg, 7),
            VargaType.D9 => sign * 9 + Part(deg, 9),
            VargaType.D10 => sign + (isOddSign ? 0 : 8) + Part(deg, 10),
            VargaType.D12 => sign + Part(deg, 12),
            VargaType.D16 => sign % 3 * 4 + Part(deg, 16),
            VargaType.D20 => VimsamsaStart(sign) + Part(deg, 20),
            VargaType.D24 => (isOddSign ? 4 : 3) + Part(deg, 24),
            VargaType.D27 => sign % 4 * 3 + Part(deg, 27),
            VargaType.D30 => TrimsamsaSign(isOddSign, deg),
            VargaType.D40 => (isOddSign ? 0 : 6) + Part(deg, 40),
            VargaType.D45 => sign % 3 * 4 + Part(deg, 45),
            VargaType.D60 => sign + Part(deg, 60),
            _ => throw new ArgumentOutOfRangeException(nameof(varga))
        };

        return (ZodiacSign)(result % 12);
    }

    public VargaChart BuildChart(VargaType varga, double ascendantLongitude,
        IReadOnlyDictionary<Planet, double> planetLongitudes)
    {
        return new VargaChart
        {
            Type = varga,
            Name = $"{varga} – {VedicNames.VargaNames[varga]}",
            Ascendant = GetVargaSign(ascendantLongitude, varga),
            Placements = planetLongitudes.ToDictionary(kv => kv.Key, kv => GetVargaSign(kv.Value, varga))
        };
    }

    /// <summary>0-based part index of <paramref name="deg"/> within a sign split into <paramref name="divisions"/>.</summary>
    private static int Part(double deg, int divisions)
    {
        var part = (int)(deg / (30.0 / divisions));
        return Math.Min(part, divisions - 1); // guard the exact 30.0 boundary
    }

    /// <summary>D2: odd signs — first half Sun's hora (Leo); even signs — first half Moon's (Cancer).</summary>
    private static int HoraSign(bool isOddSign, double deg)
    {
        var firstHalf = deg < 15.0;
        var isSunHora = isOddSign ? firstHalf : !firstHalf;
        return isSunHora ? (int)ZodiacSign.Leo : (int)ZodiacSign.Cancer;
    }

    /// <summary>D20 start: movable → Aries, fixed → Sagittarius, dual → Leo.</summary>
    private static int VimsamsaStart(int sign) => (sign % 3) switch
    {
        0 => (int)ZodiacSign.Aries,
        1 => (int)ZodiacSign.Sagittarius,
        _ => (int)ZodiacSign.Leo
    };

    /// <summary>D30: unequal Trimsamsa segments ruled by the five tara grahas.</summary>
    private static int TrimsamsaSign(bool isOddSign, double deg)
    {
        if (isOddSign)
        {
            return deg switch
            {
                < 5 => (int)ZodiacSign.Aries,        // Mars
                < 10 => (int)ZodiacSign.Aquarius,    // Saturn
                < 18 => (int)ZodiacSign.Sagittarius, // Jupiter
                < 25 => (int)ZodiacSign.Gemini,      // Mercury
                _ => (int)ZodiacSign.Libra           // Venus
            };
        }
        return deg switch
        {
            < 5 => (int)ZodiacSign.Taurus,       // Venus
            < 12 => (int)ZodiacSign.Virgo,       // Mercury
            < 20 => (int)ZodiacSign.Pisces,      // Jupiter
            < 25 => (int)ZodiacSign.Capricorn,   // Saturn
            _ => (int)ZodiacSign.Scorpio         // Mars
        };
    }
}
