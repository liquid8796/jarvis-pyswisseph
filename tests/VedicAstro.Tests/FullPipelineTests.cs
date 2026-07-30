using VedicAstro.Core.Abstractions;
using VedicAstro.Core.Domain;
using VedicAstro.Core.Export;
using VedicAstro.Core.Services;
using VedicAstro.Core.Services.Yogas;

namespace VedicAstro.Tests;

public class FullPipelineTests : IClassFixture<EphemerisFixture>
{
    private readonly ChartCalculator _calculator;

    public FullPipelineTests(EphemerisFixture fixture)
    {
        _calculator = new ChartCalculator(
            fixture.Service,
            new VargaCalculator(),
            new VimshottariDashaCalculator(),
            new PanchangaCalculator(fixture.Service),
            [new GajakesariYogaRule(), new BudhadityaYogaRule(), new ChandraMangalaYogaRule(),
             new PanchaMahapurushaYogaRule(), new KemadrumaYogaRule()]);
    }

    private static BirthData SampleBirth() => new(
        "Nguyễn Văn A", "Nam",
        new DateTime(1995, 3, 15, 8, 30, 0),
        TimeSpan.FromHours(7),
        new GeoLocation("Hà Nội", 21.0285, 105.8542));

    [Fact]
    public void Chart_IsInternallyConsistent()
    {
        var doc = _calculator.Calculate(SampleBirth(), new ChartSettings());

        Assert.Equal(9, doc.Planets.Count);
        Assert.Equal(16, doc.Vargas.Count);
        Assert.All(doc.Planets, p => Assert.InRange(p.Longitude, 0, 360));
        Assert.All(doc.Planets, p => Assert.InRange(p.House, 1, 12));
        Assert.All(doc.Planets, p => Assert.Equal(p.SpeedLongitude < 0, p.IsRetrograde));

        // D1 varga chart must agree with the planet positions.
        var d1 = doc.GetVarga(VargaType.D1);
        Assert.Equal(doc.Ascendant.Sign, d1.Ascendant);
        foreach (var p in doc.Planets)
            Assert.Equal(p.Sign, d1.Placements[p.Planet]);

        // Whole-sign: house index must follow sign offset from lagna.
        foreach (var p in doc.Planets)
            Assert.Equal(((int)p.Sign - (int)doc.Ascendant.Sign + 12) % 12 + 1, p.House);

        // Sun can never be combust or retrograde.
        var sun = doc.Get(Planet.Sun);
        Assert.False(sun.IsCombust);
        Assert.False(sun.IsRetrograde);
    }

    [Fact]
    public void Panchanga_SunriseInHanoiMidMarch_IsAroundSixAm()
    {
        var doc = _calculator.Calculate(SampleBirth(), new ChartSettings());
        Assert.NotNull(doc.Panchanga.SunriseLocal);
        Assert.InRange(doc.Panchanga.SunriseLocal!.Value.Hour, 5, 6);
        Assert.NotNull(doc.Panchanga.SunsetLocal);
        Assert.InRange(doc.Panchanga.SunsetLocal!.Value.Hour, 17, 19);

        // 1995-03-15 08:30 is after sunrise → vara = Wednesday.
        Assert.Equal(3, doc.Panchanga.VaraIndex);
    }

    [Fact]
    public void KnownFullMoon_ProducesPurnima()
    {
        // 2024-04-23 ~12:00 UT was Purnima (full moon exact at 23:49 UT).
        var birth = new BirthData("Test", "",
            new DateTime(2024, 4, 23, 19, 0, 0), TimeSpan.FromHours(7),
            new GeoLocation("Hà Nội", 21.0285, 105.8542));

        var doc = _calculator.Calculate(birth, new ChartSettings());
        Assert.Equal(15, doc.Panchanga.TithiNumber);
        Assert.True(doc.Panchanga.IsShuklaPaksha);
    }

    [Fact]
    public void MarkdownExport_English_IsFullyLocalized()
    {
        var doc = _calculator.Calculate(SampleBirth(), new ChartSettings());
        var md = new MarkdownChartExporter().Export(doc,
            new ExportOptions { CurrentInstant = new DateTime(2026, 7, 31), Language = AppLanguage.En });

        Assert.Contains("VEDIC ASTROLOGY BIRTH CHART", md);
        Assert.Contains("PLANETARY POSITIONS", md);
        Assert.Contains("INTERPRETATION REQUEST", md);
        Assert.Contains("Current dasha (2026-07-31)", md);
        Assert.DoesNotContain("Hành tinh", md); // no Vietnamese leakage
        Assert.Contains("Jarvis Pyswisseph", md);
    }

    [Fact]
    public void MarkdownExport_ContainsEverySection()
    {
        var doc = _calculator.Calculate(SampleBirth(), new ChartSettings());
        var md = new MarkdownChartExporter().Export(doc,
            new ExportOptions { CurrentInstant = new DateTime(2026, 7, 31) });

        Assert.Contains("PANCHANGA", md);
        Assert.Contains("LAGNA", md);
        Assert.Contains("VỊ TRÍ HÀNH TINH", md);
        Assert.Contains("NAVAMSA", md);
        Assert.Contains("SHODASAVARGA", md);
        Assert.Contains("VIMSHOTTARI DASHA", md);
        Assert.Contains("Dasha hiện tại (2026-07-31)", md);
        Assert.Contains("YÊU CẦU LUẬN GIẢI", md);
        Assert.Contains("Nguyễn Văn A", md);

        // Keep an artifact for manual inspection.
        File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "sample-export.md"), md);
    }

    [Fact]
    public void JsonExport_IsValidAndComplete()
    {
        var doc = _calculator.Calculate(SampleBirth(), new ChartSettings());
        var json = new JsonChartExporter().Export(doc,
            new ExportOptions { CurrentInstant = new DateTime(2026, 7, 31) });

        using var parsed = System.Text.Json.JsonDocument.Parse(json);
        var root = parsed.RootElement;
        Assert.Equal("1.1", root.GetProperty("schemaVersion").GetString());
        Assert.Equal(9, root.GetProperty("planets").GetArrayLength());
        Assert.Equal(16, root.GetProperty("vargas").GetArrayLength());
        Assert.Equal(9, root.GetProperty("vimshottariDasha").GetProperty("mahadashas").GetArrayLength());

        File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "sample-export.json"), json);
    }

    [Fact]
    public void DashaTimeline_CoversBirthPlus100Years()
    {
        var doc = _calculator.Calculate(SampleBirth(), new ChartSettings());
        Assert.Equal(doc.Birth.LocalDateTime, doc.Dashas[0].Start);
        Assert.True(doc.Dashas[^1].End > doc.Birth.LocalDateTime.AddYears(100));
    }
}
