using CommunityToolkit.Mvvm.ComponentModel;
using VedicAstro.App.Localization;
using VedicAstro.Core.Domain;
using VedicAstro.Core.Reference;

namespace VedicAstro.App.ViewModels;

/// <summary>One row of the planet table.</summary>
public sealed record PlanetRowViewModel(
    string Name,
    string Longitude,
    string Sign,
    string Nakshatra,
    string House,
    string Status,
    string Dignity,
    bool IsRetro)
{
    public static PlanetRowViewModel From(PlanetPosition p, AppLanguage lang)
    {
        var status = new List<string>();
        if (p.IsRetrograde) status.Add(UiTexts.Get("RetroStatus", lang));
        if (p.IsCombust) status.Add(UiTexts.Get("CombustStatus", lang));

        return new PlanetRowViewModel(
            Localize.Planet(p.Planet, lang),
            AngleUtil.ToDms(p.Longitude),
            $"{Localize.SignShort(p.Sign, lang)} {AngleUtil.ToSignDms(p.Longitude)}",
            $"{VedicNames.Nakshatras[p.NakshatraIndex]} · {p.Pada}",
            p.House.ToString(),
            status.Count > 0 ? string.Join(", ", status) : "—",
            Localize.Dignity(p.Dignity, lang),
            p.IsRetrograde);
    }
}

/// <summary>Simple label/value pair for info panels.</summary>
public sealed record InfoRow(string Label, string Value);

/// <summary>Node of the Vimshottari dasha tree.</summary>
public sealed partial class DashaNodeViewModel : ObservableObject
{
    [ObservableProperty]
    private bool isExpanded;

    public required string Title { get; init; }
    public required string Period { get; init; }
    public bool IsCurrent { get; init; }
    public List<DashaNodeViewModel> Children { get; init; } = [];

    public static DashaNodeViewModel From(DashaPeriod period, IReadOnlySet<DashaPeriod> currentChain, AppLanguage lang)
    {
        var isCurrent = currentChain.Contains(period);
        return new DashaNodeViewModel
        {
            Title = $"{Localize.Planet(period.Lord, lang)} · {Localize.DashaLevelName(period.Level)}",
            Period = $"{period.Start:dd/MM/yyyy} → {period.End:dd/MM/yyyy}",
            IsCurrent = isCurrent,
            IsExpanded = isCurrent && period.Level < 3,
            Children = period.SubPeriods.Select(sub => From(sub, currentChain, lang)).ToList(),
        };
    }
}
