namespace VedicAstro.Core.Domain;

/// <summary>A geographic birth place. Longitude is positive east, latitude positive north.</summary>
public sealed record GeoLocation(string Name, double Latitude, double Longitude)
{
    public override string ToString() => $"{Name} ({Latitude:0.####}°, {Longitude:0.####}°)";
}

/// <summary>Immutable birth input for a chart.</summary>
public sealed record BirthData(
    string PersonName,
    string Gender,
    DateTime LocalDateTime,
    TimeSpan UtcOffset,
    GeoLocation Location)
{
    /// <summary>Birth instant converted to UTC.</summary>
    public DateTime UtcDateTime => DateTime.SpecifyKind(LocalDateTime - UtcOffset, DateTimeKind.Utc);
}

/// <summary>Calculation options. Defaults match mainstream Jyotish software (JHora, Parashara's Light).</summary>
public sealed record ChartSettings
{
    public AyanamsaType Ayanamsa { get; init; } = AyanamsaType.Lahiri;
    public NodeType NodeType { get; init; } = NodeType.Mean;

    /// <summary>Days per dasha year. 365.25 is the widely used convention for Vimshottari.</summary>
    public double DashaYearDays { get; init; } = 365.25;
}
