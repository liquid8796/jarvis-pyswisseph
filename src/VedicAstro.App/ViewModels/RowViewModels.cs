using CommunityToolkit.Mvvm.ComponentModel;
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
    public static PlanetRowViewModel From(PlanetPosition p)
    {
        var status = new List<string>();
        if (p.IsRetrograde) status.Add("℞ nghịch hành");
        if (p.IsCombust) status.Add("thiêu đốt");

        return new PlanetRowViewModel(
            VedicNames.NameOf(p.Planet),
            AngleUtil.ToDms(p.Longitude),
            $"{VedicNames.SignVn[(int)p.Sign]} {AngleUtil.ToSignDms(p.Longitude)}",
            $"{VedicNames.Nakshatras[p.NakshatraIndex]} · {p.Pada}",
            p.House.ToString(),
            status.Count > 0 ? string.Join(", ", status) : "—",
            VedicNames.DignityVn[(int)p.Dignity],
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

    public static DashaNodeViewModel From(DashaPeriod period, IReadOnlySet<DashaPeriod> currentChain)
    {
        var levelName = period.Level switch { 1 => "Mahadasha", 2 => "Antardasha", _ => "Pratyantardasha" };
        var isCurrent = currentChain.Contains(period);
        return new DashaNodeViewModel
        {
            Title = $"{VedicNames.NameOf(period.Lord)} · {levelName}",
            Period = $"{period.Start:dd/MM/yyyy} → {period.End:dd/MM/yyyy}",
            IsCurrent = isCurrent,
            IsExpanded = isCurrent && period.Level < 3,
            Children = period.SubPeriods.Select(sub => From(sub, currentChain)).ToList(),
        };
    }
}
