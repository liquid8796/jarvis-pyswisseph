using VedicAstro.Core.Domain;
using VedicAstro.Core.Reference;

namespace VedicAstro.Core.Services;

/// <summary>Classical sign-based dignity plus combustion checks.</summary>
public static class DignityEvaluator
{
    public static Dignity Evaluate(Planet planet, double siderealLongitude)
    {
        if (planet is Planet.Rahu or Planet.Ketu)
            return Dignity.None;

        var sign = AngleUtil.SignOf(siderealLongitude);
        var deg = AngleUtil.DegreeInSign(siderealLongitude);

        var (exSign, _) = VedicNames.Exaltation[planet];
        if (sign == exSign) return Dignity.Exalted;

        var debSign = (ZodiacSign)(((int)exSign + 6) % 12);
        if (sign == debSign) return Dignity.Debilitated;

        var (mtSign, from, to) = VedicNames.Moolatrikona[planet];
        if (sign == mtSign && deg >= from && deg < to) return Dignity.Moolatrikona;

        if (VedicNames.OwnSigns[planet].Contains(sign)) return Dignity.OwnSign;

        var signLord = VedicNames.SignLords[(int)sign];
        if (VedicNames.NaturalFriends[planet].Contains(signLord)) return Dignity.Friend;
        if (VedicNames.NaturalEnemies[planet].Contains(signLord)) return Dignity.Enemy;
        return Dignity.Neutral;
    }

    /// <summary>Combustion: within the classical orb of the Sun (tighter orb when retrograde).</summary>
    public static bool IsCombust(Planet planet, double longitude, double sunLongitude, bool isRetrograde)
    {
        if (!VedicNames.CombustionOrbs.TryGetValue(planet, out var orbs))
            return false;

        var orb = isRetrograde ? orbs.Retro : orbs.Direct;
        return AngleUtil.Separation(longitude, sunLongitude) <= orb;
    }
}
