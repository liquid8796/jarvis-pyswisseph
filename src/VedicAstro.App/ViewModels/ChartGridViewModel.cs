using VedicAstro.Core.Domain;
using VedicAstro.Core.Reference;

namespace VedicAstro.App.ViewModels;

/// <summary>One planet chip drawn inside a chart cell.</summary>
public sealed record PlanetChip(string Text, bool IsRetro, bool IsNode);

/// <summary>One of the 12 sign boxes of the South-Indian chart grid.</summary>
public sealed record ChartCell(int Row, int Col, string SignAbbrev, bool IsLagna, IReadOnlyList<PlanetChip> Chips);

/// <summary>Immutable view model for one divisional chart rendered as a South-Indian grid.</summary>
public sealed class ChartGridViewModel
{
    public required string Title { get; init; }
    public required string Subtitle { get; init; }
    public required IReadOnlyList<ChartCell> Cells { get; init; }

    /// <summary>Fixed South-Indian layout: (row, col) per sign, Aries at top second column.</summary>
    private static readonly (int Row, int Col)[] Layout =
        [(0, 1), (0, 2), (0, 3), (1, 3), (2, 3), (3, 3), (3, 2), (3, 1), (3, 0), (2, 0), (1, 0), (0, 0)];

    public static ChartGridViewModel FromDocument(ChartDocument doc, VargaType type, AppLanguage lang)
    {
        var varga = doc.GetVarga(type);
        var showDegrees = type == VargaType.D1;

        var chipsBySign = Enumerable.Range(0, 12).ToDictionary(i => (ZodiacSign)i, _ => new List<PlanetChip>());
        foreach (var planet in Enum.GetValues<Planet>())
        {
            var pos = doc.Get(planet);
            var sign = varga.Placements[planet];
            var text = VedicNames.PlanetAbbrev[(int)planet];
            if (showDegrees)
                text += $" {(int)pos.DegreeInSign}°{(int)(pos.DegreeInSign % 1 * 60):00}′";
            if (pos.IsRetrograde && planet is not (Planet.Rahu or Planet.Ketu))
                text += " ℞";
            chipsBySign[sign].Add(new PlanetChip(text, pos.IsRetrograde, planet is Planet.Rahu or Planet.Ketu));
        }

        var cells = Enumerable.Range(0, 12).Select(i =>
        {
            var sign = (ZodiacSign)i;
            var (row, col) = Layout[i];
            return new ChartCell(row, col, VedicNames.SignAbbrev[i], varga.Ascendant == sign, chipsBySign[sign]);
        }).ToList();

        var ascText = type == VargaType.D1
            ? $"Lagna: {Localize.SignShort(varga.Ascendant, lang)} {AngleUtil.ToSignDms(doc.Ascendant.Longitude)}"
            : $"Lagna: {Localize.SignShort(varga.Ascendant, lang)}";

        return new ChartGridViewModel
        {
            Title = type == VargaType.D1 ? "D1 · Rasi" : $"{type} · {VedicNames.VargaNames[type].Split(' ')[0]}",
            Subtitle = ascText,
            Cells = cells,
        };
    }
}
