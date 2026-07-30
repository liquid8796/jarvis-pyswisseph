using VedicAstro.Core.Domain;

namespace VedicAstro.Core.Abstractions;

/// <summary>Raw ecliptic coordinates returned by the ephemeris backend.</summary>
public readonly record struct EclipticPosition(
    double Longitude,
    double Latitude,
    double Distance,
    double SpeedLongitude);

/// <summary>
/// Astronomical backend boundary. The only layer allowed to talk to Swiss Ephemeris,
/// so an alternative backend (JPL, mock for tests) can be swapped in.
/// </summary>
public interface IEphemerisService : IDisposable
{
    /// <summary>Human-readable description of the data source in use.</summary>
    string SourceDescription { get; }

    double ToJulianDay(DateTime utc);

    /// <summary>Inverse of <see cref="ToJulianDay"/>; returns UTC.</summary>
    DateTime FromJulianDay(double julianDayUt);

    double GetAyanamsa(double julianDayUt, AyanamsaType ayanamsa);

    /// <summary>Sidereal position (with speed) of a graha. Ketu is derived as Rahu + 180°.</summary>
    EclipticPosition CalcPlanet(double julianDayUt, Planet planet, AyanamsaType ayanamsa, NodeType nodeType);

    /// <summary>Sidereal ascendant longitude for the given place.</summary>
    double CalcAscendant(double julianDayUt, GeoLocation location, AyanamsaType ayanamsa);

    /// <summary>
    /// Sunrise and sunset (Julian day UT) on the local calendar day that starts at
    /// <paramref name="julianDayLocalMidnightUt"/>. Either value may be null near the poles.
    /// </summary>
    (double? RiseJd, double? SetJd) CalcSunRiseSet(double julianDayLocalMidnightUt, GeoLocation location);
}
