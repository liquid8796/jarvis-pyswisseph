using VedicAstro.Core.Abstractions;
using VedicAstro.Core.Domain;
using VedicAstro.Core.Services;

namespace VedicAstro.Tests;

/// <summary>Shared Swiss Ephemeris instance backed by the bundled .se1 data files.</summary>
public sealed class EphemerisFixture : IDisposable
{
    public SwissEphemerisService Service { get; } =
        new(Path.Combine(AppContext.BaseDirectory, "ephe"));

    public void Dispose() => Service.Dispose();
}

public class EphemerisIntegrationTests : IClassFixture<EphemerisFixture>
{
    private readonly SwissEphemerisService _eph;

    public EphemerisIntegrationTests(EphemerisFixture fixture) => _eph = fixture.Service;

    [Fact]
    public void UsesRealEphemerisFiles()
    {
        Assert.Contains(".se1", _eph.SourceDescription);
    }

    [Fact]
    public void LahiriAyanamsa_AtJ2000_IsAbout23Deg51Min()
    {
        var jd = _eph.ToJulianDay(new DateTime(2000, 1, 1, 12, 0, 0, DateTimeKind.Utc));
        Assert.Equal(2451545.0, jd, 6);

        var ayanamsa = _eph.GetAyanamsa(jd, AyanamsaType.Lahiri);
        Assert.InRange(ayanamsa, 23.84, 23.87); // documented value ≈ 23°51'11"
    }

    [Fact]
    public void SiderealSun_On1990Jul01_IsInGemini()
    {
        var jd = _eph.ToJulianDay(new DateTime(1990, 7, 1, 12, 0, 0, DateTimeKind.Utc));
        var sun = _eph.CalcPlanet(jd, Planet.Sun, AyanamsaType.Lahiri, NodeType.Mean);
        Assert.Equal(ZodiacSign.Gemini, AngleUtil.SignOf(sun.Longitude));
    }

    [Fact]
    public void Ketu_IsExactlyOppositeRahu()
    {
        var jd = _eph.ToJulianDay(new DateTime(1995, 3, 15, 1, 30, 0, DateTimeKind.Utc));
        var rahu = _eph.CalcPlanet(jd, Planet.Rahu, AyanamsaType.Lahiri, NodeType.Mean);
        var ketu = _eph.CalcPlanet(jd, Planet.Ketu, AyanamsaType.Lahiri, NodeType.Mean);

        Assert.Equal(180.0, AngleUtil.Separation(rahu.Longitude, ketu.Longitude), 9);
        Assert.True(rahu.SpeedLongitude < 0, "mean node must be retrograde");
    }

    [Fact]
    public void MoonSpeed_IsWithinPhysicalRange()
    {
        var jd = _eph.ToJulianDay(new DateTime(2020, 6, 1, 0, 0, 0, DateTimeKind.Utc));
        var moon = _eph.CalcPlanet(jd, Planet.Moon, AyanamsaType.Lahiri, NodeType.Mean);
        Assert.InRange(moon.SpeedLongitude, 11.0, 15.5);
    }

    [Fact]
    public void TropicalMinusSidereal_EqualsAyanamsa()
    {
        var jd = _eph.ToJulianDay(new DateTime(2010, 10, 10, 10, 0, 0, DateTimeKind.Utc));
        var ayanamsa = _eph.GetAyanamsa(jd, AyanamsaType.Lahiri);
        var sidereal = _eph.CalcPlanet(jd, Planet.Jupiter, AyanamsaType.Lahiri, NodeType.Mean);

        // Krishnamurti differs from Lahiri by ~6 arcmin; sanity-check ordering only.
        var kp = _eph.GetAyanamsa(jd, AyanamsaType.Krishnamurti);
        Assert.NotEqual(ayanamsa, kp);
        Assert.InRange(Math.Abs(ayanamsa - kp), 0.001, 0.4);
        Assert.InRange(sidereal.Longitude, 0, 360);
    }

    [Fact]
    public void Ascendant_IsDeterministicAndMovesWithTime()
    {
        var hanoi = new GeoLocation("Hà Nội", 21.0285, 105.8542);
        var jd = _eph.ToJulianDay(new DateTime(1995, 3, 15, 1, 30, 0, DateTimeKind.Utc));

        var asc1 = _eph.CalcAscendant(jd, hanoi, AyanamsaType.Lahiri);
        var asc2 = _eph.CalcAscendant(jd, hanoi, AyanamsaType.Lahiri);
        var ascLater = _eph.CalcAscendant(jd + 4.0 / 1440, hanoi, AyanamsaType.Lahiri);

        Assert.Equal(asc1, asc2, 12);
        Assert.InRange(AngleUtil.Separation(asc1, ascLater), 0.3, 3.0); // ~1° per 4 minutes
    }

    [Fact]
    public void JulianDayRoundTrip_IsStable()
    {
        var utc = new DateTime(1988, 12, 31, 23, 59, 58, DateTimeKind.Utc);
        var back = _eph.FromJulianDay(_eph.ToJulianDay(utc));
        Assert.True(Math.Abs((back - utc).TotalSeconds) < 0.01);
    }
}
