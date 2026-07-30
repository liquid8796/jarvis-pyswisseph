using VedicAstro.Core.Domain;

namespace VedicAstro.Core.Abstractions;

/// <summary>Facade that orchestrates every calculator into a complete chart.</summary>
public interface IChartCalculator
{
    ChartDocument Calculate(BirthData birth, ChartSettings settings);
}

/// <summary>Maps sidereal longitudes into divisional-chart signs (Parashara rules).</summary>
public interface IVargaCalculator
{
    ZodiacSign GetVargaSign(double siderealLongitude, VargaType varga);

    VargaChart BuildChart(VargaType varga, double ascendantLongitude,
        IReadOnlyDictionary<Planet, double> planetLongitudes);
}

/// <summary>Builds a nested dasha timeline from the natal Moon.</summary>
public interface IDashaCalculator
{
    (IReadOnlyList<DashaPeriod> Periods, Planet BalanceLord, double BalanceYears) Calculate(
        double moonLongitude, DateTime birthLocal, ChartSettings settings);
}

/// <summary>Derives the five panchanga limbs from natal luminaries.</summary>
public interface IPanchangaCalculator
{
    Panchanga Calculate(BirthData birth, double sunLongitude, double moonLongitude, double julianDayUt);
}

/// <summary>One pluggable yoga-detection rule. Register more implementations to extend.</summary>
public interface IYogaRule
{
    IEnumerable<YogaResult> Evaluate(YogaContext context);
}

/// <summary>Read-only snapshot handed to yoga rules.</summary>
public sealed record YogaContext(
    AscendantInfo Ascendant,
    IReadOnlyDictionary<Planet, PlanetPosition> Planets)
{
    /// <summary>Whole-sign house of <paramref name="p"/> counted from <paramref name="from"/>'s sign.</summary>
    public int HouseFrom(Planet from, Planet p) =>
        ((int)Planets[p].Sign - (int)Planets[from].Sign + 12) % 12 + 1;
}
