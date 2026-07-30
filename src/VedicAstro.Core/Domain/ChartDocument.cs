namespace VedicAstro.Core.Domain;

/// <summary>Aggregate root: everything computed for one birth chart.</summary>
public sealed class ChartDocument
{
    public required BirthData Birth { get; init; }
    public required ChartSettings Settings { get; init; }

    /// <summary>Julian day (UT) of the birth instant.</summary>
    public required double JulianDayUt { get; init; }

    /// <summary>Ayanamsa value in degrees at birth.</summary>
    public required double AyanamsaDegrees { get; init; }

    public required AscendantInfo Ascendant { get; init; }
    public required IReadOnlyList<PlanetPosition> Planets { get; init; }
    public required IReadOnlyList<VargaChart> Vargas { get; init; }
    public required Panchanga Panchanga { get; init; }

    /// <summary>Mahadashas (with nested antar/pratyantar) covering 120 years from birth.</summary>
    public required IReadOnlyList<DashaPeriod> Dashas { get; init; }

    /// <summary>Lord of the mahadasha running at birth.</summary>
    public required Planet DashaBalanceLord { get; init; }

    /// <summary>Years of that mahadasha still remaining at birth.</summary>
    public required double DashaBalanceYears { get; init; }

    public required IReadOnlyList<YogaResult> Yogas { get; init; }

    /// <summary>Which ephemeris backend produced the positions.</summary>
    public required string EphemerisSource { get; init; }

    public DateTime GeneratedAtUtc { get; init; } = DateTime.UtcNow;
    public string ToolVersion { get; init; } =
        typeof(ChartDocument).Assembly.GetName().Version?.ToString(3) ?? "dev";

    public PlanetPosition Get(Planet p) => Planets.First(x => x.Planet == p);

    public VargaChart GetVarga(VargaType type) => Vargas.First(v => v.Type == type);
}
