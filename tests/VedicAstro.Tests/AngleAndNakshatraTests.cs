using VedicAstro.Core.Domain;
using VedicAstro.Core.Reference;

namespace VedicAstro.Tests;

public class AngleAndNakshatraTests
{
    [Theory]
    [InlineData(0.0, 0, 1)]        // Ashwini pada 1
    [InlineData(13.30, 0, 4)]      // still Ashwini, pada 4
    [InlineData(13.34, 1, 1)]      // Bharani starts at 13°20'
    [InlineData(359.9, 26, 4)]     // Revati pada 4
    [InlineData(93.4, 7, 1)]       // Pushya starts at 93°20'
    public void NakshatraAndPada_AreMappedCorrectly(double lon, int expectedIndex, int expectedPada)
    {
        Assert.Equal(expectedIndex, AngleUtil.NakshatraIndexOf(lon));
        Assert.Equal(expectedPada, AngleUtil.PadaOf(lon));
    }

    [Theory]
    [InlineData(0, Planet.Ketu)]     // Ashwini
    [InlineData(1, Planet.Venus)]    // Bharani
    [InlineData(8, Planet.Mercury)]  // Ashlesha
    [InlineData(9, Planet.Ketu)]     // Magha restarts the cycle
    [InlineData(26, Planet.Mercury)] // Revati
    public void NakshatraLords_FollowVimshottariCycle(int nakshatraIndex, Planet expectedLord)
    {
        Assert.Equal(expectedLord, VedicNames.LordOfNakshatra(nakshatraIndex));
    }

    [Theory]
    [InlineData(-30.0, 330.0)]
    [InlineData(370.0, 10.0)]
    [InlineData(720.0, 0.0)]
    public void Normalize360_WrapsIntoRange(double input, double expected)
    {
        Assert.Equal(expected, AngleUtil.Normalize360(input), 9);
    }

    [Fact]
    public void Separation_IsCircular()
    {
        Assert.Equal(20.0, AngleUtil.Separation(350.0, 10.0), 9);
        Assert.Equal(180.0, AngleUtil.Separation(0.0, 180.0), 9);
    }

    [Fact]
    public void ToDms_RoundsSecondsWithCarry()
    {
        Assert.Equal("16°00′00″", AngleUtil.ToDms(15.99999));
        Assert.Equal("15°30′00″", AngleUtil.ToDms(15.5));
    }
}
