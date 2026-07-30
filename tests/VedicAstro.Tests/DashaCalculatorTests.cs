using VedicAstro.Core.Domain;
using VedicAstro.Core.Services;

namespace VedicAstro.Tests;

public class DashaCalculatorTests
{
    private readonly VimshottariDashaCalculator _calc = new();
    private static readonly DateTime Birth = new(1995, 3, 15, 8, 30, 0);
    private static readonly ChartSettings Settings = new();

    [Fact]
    public void MoonAtQuarterOfAshwini_LeavesThreeQuartersOfKetuDasha()
    {
        // Ashwini spans 0°–13°20'; Moon at 10° has consumed 75 % of it.
        var (periods, balanceLord, balanceYears) = _calc.Calculate(10.0, Birth, Settings);

        Assert.Equal(Planet.Ketu, periods[0].Lord);
        Assert.Equal(Planet.Ketu, balanceLord);
        Assert.Equal(1.75, balanceYears, 6);

        var remainingDays = (periods[0].End - Birth).TotalDays;
        Assert.Equal(7 * 0.25 * 365.25, remainingDays, 0); // 1.75 years left
        Assert.Equal(Planet.Venus, periods[1].Lord);       // sequence continues
    }

    [Fact]
    public void NineMahadashas_Cover120YearsMinusElapsedBalance()
    {
        // Moon at 205° = 37.5 % into nakshatra #15 (Jupiter, 16y) → 6y elapsed before birth.
        var (periods, _, _) = _calc.Calculate(205.0, Birth, Settings);

        Assert.Equal(9, periods.Count);
        Assert.Equal(Planet.Jupiter, periods[0].Lord);

        var totalYears = periods.Sum(p => (p.End - p.Start).TotalDays) / Settings.DashaYearDays;
        Assert.Equal(120.0 - 6.0, totalYears, 2);
    }

    [Fact]
    public void FirstMahadasha_StartsAtBirthAfterClamping()
    {
        var (periods, _, _) = _calc.Calculate(200.0, Birth, Settings);
        Assert.Equal(Birth, periods[0].Start);
        Assert.True(periods[0].SubPeriods.All(s => s.End > Birth));
    }

    [Fact]
    public void AntardashaSequence_StartsWithMahaLordAndIsContiguous()
    {
        var (periods, _, _) = _calc.Calculate(0.0, Birth, Settings); // full Ketu dasha from birth
        var maha = periods[0];

        Assert.Equal(Planet.Ketu, maha.SubPeriods[0].Lord);
        Assert.Equal(9, maha.SubPeriods.Count);
        Assert.Equal(maha.Start, maha.SubPeriods[0].Start);
        Assert.Equal(maha.End, maha.SubPeriods[^1].End);

        for (var i = 1; i < maha.SubPeriods.Count; i++)
            Assert.Equal(maha.SubPeriods[i - 1].End, maha.SubPeriods[i].Start);

        // Ketu–Ketu antardasha = 7 * 7/120 years.
        var firstLen = (maha.SubPeriods[0].End - maha.SubPeriods[0].Start).TotalDays;
        Assert.Equal(7.0 * 7 / 120 * 365.25, firstLen, 0);
    }

    [Fact]
    public void PratyantarLevel_IsGeneratedAndNested()
    {
        var (periods, _, _) = _calc.Calculate(0.0, Birth, Settings);
        var antar = periods[0].SubPeriods[1];          // Ketu maha → Venus antar
        Assert.Equal(9, antar.SubPeriods.Count);
        Assert.Equal(Planet.Venus, antar.SubPeriods[0].Lord); // pratyantar starts from antar lord
        Assert.All(antar.SubPeriods, p => Assert.Equal(3, p.Level));
    }
}
