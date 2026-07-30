using VedicAstro.Core.Domain;
using VedicAstro.Core.Services;

namespace VedicAstro.Tests;

public class VargaCalculatorTests
{
    private readonly VargaCalculator _calc = new();

    private static double Lon(ZodiacSign sign, double deg) => (int)sign * 30.0 + deg;

    [Theory]
    // D9 – classic navamsa checks
    [InlineData(ZodiacSign.Aries, 10.0, VargaType.D9, ZodiacSign.Cancer)]      // 4th navamsa of Aries
    [InlineData(ZodiacSign.Aries, 1.0, VargaType.D9, ZodiacSign.Aries)]        // vargottama
    [InlineData(ZodiacSign.Taurus, 5.0, VargaType.D9, ZodiacSign.Aquarius)]    // Taurus starts at Capricorn
    [InlineData(ZodiacSign.Gemini, 0.5, VargaType.D9, ZodiacSign.Libra)]       // Gemini starts at Libra
    [InlineData(ZodiacSign.Pisces, 29.0, VargaType.D9, ZodiacSign.Pisces)]     // last navamsa of Pisces = vargottama
    // D2 – hora only yields Cancer/Leo
    [InlineData(ZodiacSign.Aries, 10.0, VargaType.D2, ZodiacSign.Leo)]
    [InlineData(ZodiacSign.Aries, 20.0, VargaType.D2, ZodiacSign.Cancer)]
    [InlineData(ZodiacSign.Taurus, 10.0, VargaType.D2, ZodiacSign.Cancer)]
    [InlineData(ZodiacSign.Taurus, 20.0, VargaType.D2, ZodiacSign.Leo)]
    // D3 – drekkana: same, 5th, 9th
    [InlineData(ZodiacSign.Leo, 5.0, VargaType.D3, ZodiacSign.Leo)]
    [InlineData(ZodiacSign.Leo, 15.0, VargaType.D3, ZodiacSign.Sagittarius)]
    [InlineData(ZodiacSign.Leo, 25.0, VargaType.D3, ZodiacSign.Aries)]
    // D10 – even sign starts from its 9th
    [InlineData(ZodiacSign.Capricorn, 15.0, VargaType.D10, ZodiacSign.Aquarius)]
    [InlineData(ZodiacSign.Aries, 0.5, VargaType.D10, ZodiacSign.Aries)]
    // D12 – counted from the sign itself
    [InlineData(ZodiacSign.Cancer, 6.0, VargaType.D12, ZodiacSign.Virgo)]
    // D30 – unequal segments
    [InlineData(ZodiacSign.Aries, 26.0, VargaType.D30, ZodiacSign.Libra)]
    [InlineData(ZodiacSign.Aries, 3.0, VargaType.D30, ZodiacSign.Aries)]
    [InlineData(ZodiacSign.Taurus, 3.0, VargaType.D30, ZodiacSign.Taurus)]
    [InlineData(ZodiacSign.Taurus, 27.0, VargaType.D30, ZodiacSign.Scorpio)]
    // D60 – 0.5° parts from the sign itself
    [InlineData(ZodiacSign.Aries, 0.4, VargaType.D60, ZodiacSign.Aries)]
    [InlineData(ZodiacSign.Aries, 29.9, VargaType.D60, ZodiacSign.Pisces)]
    public void GetVargaSign_MatchesParasharaRules(ZodiacSign sign, double deg, VargaType varga, ZodiacSign expected)
    {
        Assert.Equal(expected, _calc.GetVargaSign(Lon(sign, deg), varga));
    }

    [Fact]
    public void D2_OnlyEverProducesCancerOrLeo()
    {
        for (var lon = 0.25; lon < 360; lon += 0.5)
        {
            var hora = _calc.GetVargaSign(lon, VargaType.D2);
            Assert.True(hora is ZodiacSign.Cancer or ZodiacSign.Leo);
        }
    }

    [Fact]
    public void EveryVarga_HandlesFullCircleWithoutOverflow()
    {
        foreach (var varga in Enum.GetValues<VargaType>())
            for (var lon = 0.0; lon < 360; lon += 0.1)
                _ = _calc.GetVargaSign(lon, varga); // must not throw
    }
}
