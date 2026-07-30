namespace VedicAstro.Core.Domain;

/// <summary>Fully resolved sidereal position of one graha in the rasi (D1) chart.</summary>
public sealed class PlanetPosition
{
    public required Planet Planet { get; init; }

    /// <summary>Sidereal (nirayana) ecliptic longitude in degrees [0, 360).</summary>
    public required double Longitude { get; init; }

    /// <summary>Ecliptic latitude in degrees.</summary>
    public double EclipticLatitude { get; init; }

    /// <summary>Daily motion in longitude (degrees/day); negative = retrograde.</summary>
    public double SpeedLongitude { get; init; }

    public bool IsRetrograde { get; init; }
    public bool IsCombust { get; init; }
    public Dignity Dignity { get; init; }

    /// <summary>Whole-sign house (1..12) counted from the lagna sign.</summary>
    public int House { get; init; }

    public ZodiacSign Sign => AngleUtil.SignOf(Longitude);
    public double DegreeInSign => AngleUtil.DegreeInSign(Longitude);
    public int NakshatraIndex => AngleUtil.NakshatraIndexOf(Longitude);
    public int Pada => AngleUtil.PadaOf(Longitude);
}

/// <summary>Sidereal ascendant (lagna) of a chart.</summary>
public sealed class AscendantInfo
{
    public required double Longitude { get; init; }

    public ZodiacSign Sign => AngleUtil.SignOf(Longitude);
    public double DegreeInSign => AngleUtil.DegreeInSign(Longitude);
    public int NakshatraIndex => AngleUtil.NakshatraIndexOf(Longitude);
    public int Pada => AngleUtil.PadaOf(Longitude);
}
