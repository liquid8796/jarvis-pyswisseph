namespace VedicAstro.Core.Domain;

/// <summary>One Vimshottari period at any nesting level (maha → antar → pratyantar).</summary>
public sealed class DashaPeriod
{
    public required Planet Lord { get; init; }

    /// <summary>1 = mahadasha, 2 = antardasha, 3 = pratyantardasha.</summary>
    public required int Level { get; init; }

    /// <summary>Start in the birth place's local time.</summary>
    public required DateTime Start { get; init; }
    public required DateTime End { get; init; }

    public List<DashaPeriod> SubPeriods { get; init; } = [];

    public bool Contains(DateTime instant) => instant >= Start && instant < End;
}
