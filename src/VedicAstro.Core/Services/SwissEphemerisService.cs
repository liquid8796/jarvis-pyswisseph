using SwissEphNet;
using VedicAstro.Core.Abstractions;
using VedicAstro.Core.Domain;

namespace VedicAstro.Core.Services;

/// <summary>
/// Adapter over SwissEphNet (the .NET port of the Swiss Ephemeris).
/// Uses the high-precision .se1 data files when present in <c>ephemerisDirectory</c>,
/// otherwise falls back to the built-in Moshier theory (~0.1″ accuracy — still far
/// beyond the arc-minute precision astrology requires).
/// SwissEph is not thread-safe, so every call is serialized behind a lock.
/// </summary>
public sealed class SwissEphemerisService : IEphemerisService
{
    private readonly SwissEph _swe = new();
    private readonly Lock _gate = new();
    private readonly string? _ephemerisDirectory;
    private readonly int _baseFlags;

    public string SourceDescription { get; }

    public SwissEphemerisService(string? ephemerisDirectory)
    {
        _ephemerisDirectory = ephemerisDirectory;

        var hasFiles = ephemerisDirectory is not null
            && File.Exists(Path.Combine(ephemerisDirectory, "sepl_18.se1"))
            && File.Exists(Path.Combine(ephemerisDirectory, "semo_18.se1"));

        if (hasFiles)
        {
            _swe.OnLoadFile += ResolveDataFile;
            _swe.swe_set_ephe_path(ephemerisDirectory);
            _baseFlags = SwissEph.SEFLG_SWIEPH;
            SourceDescription = "Swiss Ephemeris (tệp dữ liệu .se1, độ chính xác tối đa)";
        }
        else
        {
            _baseFlags = SwissEph.SEFLG_MOSEPH;
            SourceDescription = "Swiss Ephemeris – Moshier (không cần tệp dữ liệu, sai số < 0.1″)";
        }
    }

    private void ResolveDataFile(object? sender, LoadFileEventArgs e)
    {
        // SwissEph asks for paths like "<ephe_path>\sepl_18.se1"; resolve by file name.
        var fileName = Path.GetFileName(e.FileName.Replace('\\', Path.DirectorySeparatorChar));
        var candidate = Path.Combine(_ephemerisDirectory!, fileName);
        e.File = File.Exists(candidate) ? File.OpenRead(candidate) : null;
    }

    public double ToJulianDay(DateTime utc)
    {
        var hour = utc.Hour + utc.Minute / 60.0 + utc.Second / 3600.0 + utc.Millisecond / 3_600_000.0;
        lock (_gate)
        {
            return _swe.swe_julday(utc.Year, utc.Month, utc.Day, hour, SwissEph.SE_GREG_CAL);
        }
    }

    public DateTime FromJulianDay(double julianDayUt)
    {
        int y = 0, m = 0, d = 0;
        double hour = 0;
        lock (_gate)
        {
            _swe.swe_revjul(julianDayUt, SwissEph.SE_GREG_CAL, ref y, ref m, ref d, ref hour);
        }
        return new DateTime(y, m, d, 0, 0, 0, DateTimeKind.Utc).AddHours(hour);
    }

    public double GetAyanamsa(double julianDayUt, AyanamsaType ayanamsa)
    {
        lock (_gate)
        {
            SetSiderealMode(ayanamsa);
            return _swe.swe_get_ayanamsa_ut(julianDayUt);
        }
    }

    public EclipticPosition CalcPlanet(double julianDayUt, Planet planet, AyanamsaType ayanamsa, NodeType nodeType)
    {
        if (planet == Planet.Ketu)
        {
            var rahu = CalcPlanet(julianDayUt, Planet.Rahu, ayanamsa, nodeType);
            return rahu with
            {
                Longitude = AngleUtil.Normalize360(rahu.Longitude + 180.0),
                Latitude = -rahu.Latitude
            };
        }

        var ipl = planet switch
        {
            Planet.Sun => SwissEph.SE_SUN,
            Planet.Moon => SwissEph.SE_MOON,
            Planet.Mars => SwissEph.SE_MARS,
            Planet.Mercury => SwissEph.SE_MERCURY,
            Planet.Jupiter => SwissEph.SE_JUPITER,
            Planet.Venus => SwissEph.SE_VENUS,
            Planet.Saturn => SwissEph.SE_SATURN,
            Planet.Rahu => nodeType == NodeType.Mean ? SwissEph.SE_MEAN_NODE : SwissEph.SE_TRUE_NODE,
            _ => throw new ArgumentOutOfRangeException(nameof(planet))
        };

        var xx = new double[6];
        string serr = string.Empty;
        lock (_gate)
        {
            SetSiderealMode(ayanamsa);
            var flags = _baseFlags | SwissEph.SEFLG_SIDEREAL | SwissEph.SEFLG_SPEED;
            var ret = _swe.swe_calc_ut(julianDayUt, ipl, flags, xx, ref serr);
            if (ret < 0)
                throw new InvalidOperationException($"Swiss Ephemeris error for {planet}: {serr}");
        }

        return new EclipticPosition(
            Longitude: AngleUtil.Normalize360(xx[0]),
            Latitude: xx[1],
            Distance: xx[2],
            SpeedLongitude: xx[3]);
    }

    public double CalcAscendant(double julianDayUt, GeoLocation location, AyanamsaType ayanamsa)
    {
        var cusps = new double[13];
        var ascmc = new double[10];
        lock (_gate)
        {
            SetSiderealMode(ayanamsa);
            // 'W' = whole-sign; only ascmc[0] (the ascendant degree) is consumed.
            _swe.swe_houses_ex(julianDayUt, SwissEph.SEFLG_SIDEREAL, location.Latitude, location.Longitude,
                'W', cusps, ascmc);
        }
        return AngleUtil.Normalize360(ascmc[0]);
    }

    public (double? RiseJd, double? SetJd) CalcSunRiseSet(double julianDayLocalMidnightUt, GeoLocation location)
    {
        double? Find(int rsmi)
        {
            var geopos = new double[] { location.Longitude, location.Latitude, 0 };
            double tret = 0;
            string serr = string.Empty;
            lock (_gate)
            {
                var ret = _swe.swe_rise_trans(julianDayLocalMidnightUt, SwissEph.SE_SUN, string.Empty,
                    _baseFlags, rsmi, geopos, 1013.25, 15, ref tret, ref serr);
                return ret == 0 ? tret : null;
            }
        }

        return (Find(SwissEph.SE_CALC_RISE), Find(SwissEph.SE_CALC_SET));
    }

    private void SetSiderealMode(AyanamsaType ayanamsa)
    {
        var mode = ayanamsa switch
        {
            AyanamsaType.Lahiri => SwissEph.SE_SIDM_LAHIRI,
            AyanamsaType.Raman => SwissEph.SE_SIDM_RAMAN,
            AyanamsaType.Krishnamurti => SwissEph.SE_SIDM_KRISHNAMURTI,
            AyanamsaType.TrueChitrapaksha => SwissEph.SE_SIDM_TRUE_CITRA,
            _ => SwissEph.SE_SIDM_LAHIRI
        };
        _swe.swe_set_sid_mode(mode, 0, 0);
    }

    public void Dispose()
    {
        lock (_gate)
        {
            _swe.swe_close();
            _swe.Dispose();
        }
    }
}
