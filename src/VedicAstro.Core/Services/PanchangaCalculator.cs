using VedicAstro.Core.Abstractions;
using VedicAstro.Core.Domain;
using VedicAstro.Core.Reference;

namespace VedicAstro.Core.Services;

/// <summary>
/// Panchanga from natal sidereal luminaries. Tithi/karana derive from the Moon–Sun
/// elongation (ayanamsa-independent); yoga and nakshatra use nirayana values per tradition.
/// The vara (weekday) follows the Vedic day starting at sunrise.
/// </summary>
public sealed class PanchangaCalculator : IPanchangaCalculator
{
    private readonly IEphemerisService _ephemeris;

    public PanchangaCalculator(IEphemerisService ephemeris) => _ephemeris = ephemeris;

    public Panchanga Calculate(BirthData birth, double sunLongitude, double moonLongitude, double julianDayUt)
    {
        var elongation = AngleUtil.Normalize360(moonLongitude - sunLongitude);

        // Tithi: 12° of elongation each; 0-based index 0..29.
        var tithiIndex = Math.Min(29, (int)(elongation / 12.0));
        var paksha = tithiIndex < 15 ? "Shukla (trăng tròn dần)" : "Krishna (trăng khuyết dần)";
        var tithiName = (tithiIndex % 15, tithiIndex) switch
        {
            (14, 14) => "Purnima (rằm)",
            (14, 29) => "Amavasya (không trăng)",
            var (i, _) => VedicNames.TithiNames[i]
        };

        // Yoga: sum of nirayana longitudes divided into 27 parts.
        var yogaIndex = Math.Min(26, (int)(AngleUtil.Normalize360(sunLongitude + moonLongitude) / AngleUtil.NakshatraSpan));

        // Karana: half-tithi, index 0..59.
        var karanaIndex = Math.Min(59, (int)(elongation / 6.0));

        var nakIndex = AngleUtil.NakshatraIndexOf(moonLongitude);

        var (sunrise, sunset) = ComputeSunriseSunset(birth);
        var varaIndex = ComputeVaraIndex(birth, sunrise);

        return new Panchanga
        {
            TithiNumber = tithiIndex + 1,
            TithiName = tithiName,
            Paksha = paksha,
            VaraIndex = varaIndex,
            VaraName = VedicNames.VaraNames[varaIndex],
            NakshatraIndex = nakIndex,
            NakshatraName = VedicNames.Nakshatras[nakIndex],
            NakshatraPada = AngleUtil.PadaOf(moonLongitude),
            NakshatraLord = VedicNames.LordOfNakshatra(nakIndex),
            YogaIndex = yogaIndex,
            YogaName = VedicNames.YogaNames[yogaIndex],
            KaranaIndex = karanaIndex,
            KaranaName = VedicNames.KaranaName(karanaIndex),
            SunriseLocal = sunrise,
            SunsetLocal = sunset,
        };
    }

    private (DateTime? Sunrise, DateTime? Sunset) ComputeSunriseSunset(BirthData birth)
    {
        var localMidnightUtc = birth.LocalDateTime.Date - birth.UtcOffset;
        var jdMidnight = _ephemeris.ToJulianDay(DateTime.SpecifyKind(localMidnightUtc, DateTimeKind.Utc));
        var (riseJd, setJd) = _ephemeris.CalcSunRiseSet(jdMidnight, birth.Location);

        DateTime? ToLocal(double? jd) =>
            jd is null ? null : _ephemeris.FromJulianDay(jd.Value) + birth.UtcOffset;

        return (ToLocal(riseJd), ToLocal(setJd));
    }

    /// <summary>Vedic weekday: births before sunrise belong to the previous civil day's vara.</summary>
    private static int ComputeVaraIndex(BirthData birth, DateTime? sunriseLocal)
    {
        var date = birth.LocalDateTime;
        if (sunriseLocal is not null && date < sunriseLocal.Value)
            date = date.AddDays(-1);
        return (int)date.DayOfWeek;
    }
}
