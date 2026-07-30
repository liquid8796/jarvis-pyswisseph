using VedicAstro.Core.Abstractions;
using VedicAstro.Core.Domain;
using VedicAstro.Core.Reference;

namespace VedicAstro.Core.Services;

/// <summary>
/// Vimshottari dasha timeline from the natal Moon's nakshatra.
/// Builds three levels (maha → antar → pratyantar) covering the full 120-year cycle;
/// periods that ended before birth are dropped and the first period is clamped to birth.
/// </summary>
public sealed class VimshottariDashaCalculator : IDashaCalculator
{
    public (IReadOnlyList<DashaPeriod> Periods, string BalanceText) Calculate(
        double moonLongitude, DateTime birthLocal, ChartSettings settings)
    {
        var yearDays = settings.DashaYearDays;
        var nakIndex = AngleUtil.NakshatraIndexOf(moonLongitude);
        var fractionElapsed = AngleUtil.NakshatraFraction(moonLongitude);

        var seq = VedicNames.VimshottariSequence;
        var startSeqIndex = nakIndex % 9;

        // True start of the running mahadasha (before birth).
        var firstLordYears = seq[startSeqIndex].Years;
        var elapsedDays = firstLordYears * fractionElapsed * yearDays;
        var cursor = birthLocal.AddDays(-elapsedDays);

        var mahas = new List<DashaPeriod>(9);
        for (var i = 0; i < 9; i++)
        {
            var (lord, years) = seq[(startSeqIndex + i) % 9];
            var start = cursor;
            var end = start.AddDays(years * yearDays);
            cursor = end;

            var maha = new DashaPeriod { Lord = lord, Level = 1, Start = start, End = end };
            BuildSubPeriods(maha, (startSeqIndex + i) % 9, yearDays, depth: 3);
            mahas.Add(maha);
        }

        ClampToBirth(mahas, birthLocal);

        var balanceYears = firstLordYears * (1 - fractionElapsed);
        var balanceText = FormatBalance(seq[startSeqIndex].Lord, balanceYears);
        return (mahas, balanceText);
    }

    /// <summary>Splits a period into 9 sub-periods proportional to the lords' years, starting from its own lord.</summary>
    private static void BuildSubPeriods(DashaPeriod parent, int parentSeqIndex, double yearDays, int depth)
    {
        if (parent.Level >= depth) return;

        var seq = VedicNames.VimshottariSequence;
        var totalDays = (parent.End - parent.Start).TotalDays;
        var cursor = parent.Start;

        for (var i = 0; i < 9; i++)
        {
            var seqIndex = (parentSeqIndex + i) % 9;
            var (lord, years) = seq[seqIndex];
            var lengthDays = totalDays * years / VedicNames.VimshottariTotalYears;
            var start = cursor;
            var end = i == 8 ? parent.End : start.AddDays(lengthDays); // absorb rounding into the last slot
            cursor = end;

            var sub = new DashaPeriod { Lord = lord, Level = parent.Level + 1, Start = start, End = end };
            BuildSubPeriods(sub, seqIndex, yearDays, depth);
            parent.SubPeriods.Add(sub);
        }
    }

    /// <summary>Drops sub-periods that ended before birth and clamps the first remaining start to birth.</summary>
    private static void ClampToBirth(List<DashaPeriod> periods, DateTime birth)
    {
        var first = periods[0];
        first.SubPeriods.RemoveAll(p => p.End <= birth);
        if (first.SubPeriods.Count > 0)
            ClampToBirth(first.SubPeriods, birth);

        // DashaPeriod is init-only; rebuild the clamped head instead of mutating.
        if (first.Start < birth)
        {
            periods[0] = new DashaPeriod
            {
                Lord = first.Lord,
                Level = first.Level,
                Start = birth,
                End = first.End,
                SubPeriods = first.SubPeriods
            };
        }
    }

    private static string FormatBalance(Planet lord, double years)
    {
        var y = (int)years;
        var monthsTotal = (years - y) * 12.0;
        var m = (int)monthsTotal;
        var d = (int)Math.Round((monthsTotal - m) * 30.0);
        return $"{VedicNames.NameOf(lord)}: {y} năm {m} tháng {d} ngày";
    }
}
