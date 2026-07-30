using VedicAstro.Core.Abstractions;
using VedicAstro.Core.Domain;

namespace VedicAstro.Core.Services;

/// <summary>
/// Facade orchestrating ephemeris, varga, panchanga, dasha and yoga services
/// into a complete <see cref="ChartDocument"/>.
/// </summary>
public sealed class ChartCalculator : IChartCalculator
{
    private static readonly VargaType[] AllVargas =
        [VargaType.D1, VargaType.D2, VargaType.D3, VargaType.D4, VargaType.D7, VargaType.D9,
         VargaType.D10, VargaType.D12, VargaType.D16, VargaType.D20, VargaType.D24, VargaType.D27,
         VargaType.D30, VargaType.D40, VargaType.D45, VargaType.D60];

    private readonly IEphemerisService _ephemeris;
    private readonly IVargaCalculator _varga;
    private readonly IDashaCalculator _dasha;
    private readonly IPanchangaCalculator _panchanga;
    private readonly IEnumerable<IYogaRule> _yogaRules;

    public ChartCalculator(
        IEphemerisService ephemeris,
        IVargaCalculator varga,
        IDashaCalculator dasha,
        IPanchangaCalculator panchanga,
        IEnumerable<IYogaRule> yogaRules)
    {
        _ephemeris = ephemeris;
        _varga = varga;
        _dasha = dasha;
        _panchanga = panchanga;
        _yogaRules = yogaRules;
    }

    public ChartDocument Calculate(BirthData birth, ChartSettings settings)
    {
        var jd = _ephemeris.ToJulianDay(birth.UtcDateTime);
        var ayanamsa = _ephemeris.GetAyanamsa(jd, settings.Ayanamsa);

        var ascLongitude = _ephemeris.CalcAscendant(jd, birth.Location, settings.Ayanamsa);
        var ascendant = new AscendantInfo { Longitude = ascLongitude };

        var raw = Enum.GetValues<Planet>()
            .ToDictionary(p => p, p => _ephemeris.CalcPlanet(jd, p, settings.Ayanamsa, settings.NodeType));

        var sunLongitude = raw[Planet.Sun].Longitude;
        var positions = raw.Select(kv =>
        {
            var (planet, pos) = kv;
            var retro = pos.SpeedLongitude < 0;
            return new PlanetPosition
            {
                Planet = planet,
                Longitude = pos.Longitude,
                EclipticLatitude = pos.Latitude,
                SpeedLongitude = pos.SpeedLongitude,
                IsRetrograde = retro,
                IsCombust = DignityEvaluator.IsCombust(planet, pos.Longitude, sunLongitude, retro),
                Dignity = DignityEvaluator.Evaluate(planet, pos.Longitude),
                House = ((int)AngleUtil.SignOf(pos.Longitude) - (int)ascendant.Sign + 12) % 12 + 1,
            };
        }).ToList();

        var longitudes = raw.ToDictionary(kv => kv.Key, kv => kv.Value.Longitude);
        var vargas = AllVargas
            .Select(v => _varga.BuildChart(v, ascLongitude, longitudes))
            .ToList();

        var panchanga = _panchanga.Calculate(birth, sunLongitude, longitudes[Planet.Moon], jd);
        var (dashas, balanceLord, balanceYears) =
            _dasha.Calculate(longitudes[Planet.Moon], birth.LocalDateTime, settings);

        var yogaContext = new YogaContext(ascendant, positions.ToDictionary(p => p.Planet));
        var yogas = _yogaRules.SelectMany(rule => rule.Evaluate(yogaContext)).ToList();

        return new ChartDocument
        {
            Birth = birth,
            Settings = settings,
            JulianDayUt = jd,
            AyanamsaDegrees = ayanamsa,
            Ascendant = ascendant,
            Planets = positions,
            Vargas = vargas,
            Panchanga = panchanga,
            Dashas = dashas,
            DashaBalanceLord = balanceLord,
            DashaBalanceYears = balanceYears,
            Yogas = yogas,
            EphemerisSource = _ephemeris.SourceDescription,
        };
    }
}
