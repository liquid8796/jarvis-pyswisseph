namespace VedicAstro.Core.Domain;

/// <summary>Sign placements of the lagna and all grahas in one divisional chart.</summary>
public sealed class VargaChart
{
    public required VargaType Type { get; init; }
    public required string Name { get; init; }
    public required ZodiacSign Ascendant { get; init; }
    public required IReadOnlyDictionary<Planet, ZodiacSign> Placements { get; init; }
}
