using System.Text.Json;
using System.Text.Json.Serialization;
using VedicAstro.Core.Abstractions;
using VedicAstro.Core.Domain;
using VedicAstro.Core.Reference;

namespace VedicAstro.Core.Export;

/// <summary>
/// Machine-readable export: a stable, self-describing JSON shape (schemaVersion for
/// forward compatibility) that mirrors everything in the Markdown export.
/// </summary>
public sealed class JsonChartExporter : IChartExporter
{
    public string FormatName => "JSON (dữ liệu máy đọc)";
    public string FileExtension => ".json";

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public string Export(ChartDocument doc, ExportOptions? options = null)
    {
        options ??= new ExportOptions();
        var lang = options.Language;
        var now = options.CurrentInstant ?? DateTime.Now;
        var currentChain = MarkdownChartExporter.FindCurrentChain(doc.Dashas, now);

        var dto = new
        {
            schemaVersion = "1.1",
            generator = new { tool = Localize.ToolName, version = doc.ToolVersion, generatedAtUtc = doc.GeneratedAtUtc },
            language = lang.ToString(),
            birth = new
            {
                name = doc.Birth.PersonName,
                gender = doc.Birth.Gender,
                localDateTime = doc.Birth.LocalDateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                utcOffset = doc.Birth.UtcOffset.ToString(),
                location = new
                {
                    doc.Birth.Location.Name,
                    doc.Birth.Location.Latitude,
                    doc.Birth.Location.Longitude,
                },
            },
            settings = new
            {
                zodiac = "sidereal",
                ayanamsa = doc.Settings.Ayanamsa.ToString(),
                ayanamsaDegrees = doc.AyanamsaDegrees,
                nodeType = doc.Settings.NodeType.ToString(),
                houseSystem = "WholeSign",
                ephemerisSource = doc.EphemerisSource,
                julianDayUt = doc.JulianDayUt,
            },
            ascendant = new
            {
                longitude = doc.Ascendant.Longitude,
                sign = doc.Ascendant.Sign.ToString(),
                degreeInSign = doc.Ascendant.DegreeInSign,
                nakshatra = VedicNames.Nakshatras[doc.Ascendant.NakshatraIndex],
                pada = doc.Ascendant.Pada,
            },
            planets = doc.Planets.Select(p => new
            {
                planet = p.Planet.ToString(),
                longitude = p.Longitude,
                sign = p.Sign.ToString(),
                degreeInSign = p.DegreeInSign,
                nakshatra = VedicNames.Nakshatras[p.NakshatraIndex],
                pada = p.Pada,
                house = p.House,
                speedLongitude = p.SpeedLongitude,
                isRetrograde = p.IsRetrograde,
                isCombust = p.IsCombust,
                dignity = p.Dignity.ToString(),
            }),
            panchanga = new
            {
                tithi = new
                {
                    number = doc.Panchanga.TithiNumber,
                    name = Localize.Tithi(doc.Panchanga.TithiNumber, lang),
                    paksha = Localize.Paksha(doc.Panchanga.IsShuklaPaksha, lang),
                },
                vara = Localize.Vara(doc.Panchanga.VaraIndex, lang),
                nakshatra = new
                {
                    name = VedicNames.Nakshatras[doc.Panchanga.NakshatraIndex],
                    pada = doc.Panchanga.NakshatraPada,
                    lord = doc.Panchanga.NakshatraLord.ToString(),
                },
                yoga = VedicNames.YogaNames[doc.Panchanga.YogaIndex],
                karana = VedicNames.KaranaName(doc.Panchanga.KaranaIndex),
                sunriseLocal = doc.Panchanga.SunriseLocal?.ToString("yyyy-MM-dd HH:mm:ss"),
                sunsetLocal = doc.Panchanga.SunsetLocal?.ToString("yyyy-MM-dd HH:mm:ss"),
            },
            vargas = doc.Vargas.Select(v => new
            {
                type = v.Type.ToString(),
                name = v.Name,
                ascendant = v.Ascendant.ToString(),
                placements = v.Placements.ToDictionary(kv => kv.Key.ToString(), kv => kv.Value.ToString()),
            }),
            vimshottariDasha = new
            {
                balanceAtBirth = Localize.Balance(doc.DashaBalanceLord, doc.DashaBalanceYears, lang),
                currentAt = now.ToString("yyyy-MM-dd HH:mm:ss"),
                currentChain = currentChain.Select(p => new
                {
                    level = p.Level,
                    lord = p.Lord.ToString(),
                    start = p.Start.ToString("yyyy-MM-dd"),
                    end = p.End.ToString("yyyy-MM-dd"),
                }),
                mahadashas = doc.Dashas.Select(SerializePeriod),
            },
            yogas = doc.Yogas.Select(y => new { y.Name, Description = y.Description(lang) }),
        };

        return JsonSerializer.Serialize(dto, Options);
    }

    private static object SerializePeriod(DashaPeriod p) => new
    {
        lord = p.Lord.ToString(),
        start = p.Start.ToString("yyyy-MM-dd HH:mm"),
        end = p.End.ToString("yyyy-MM-dd HH:mm"),
        subPeriods = p.SubPeriods.Select(SerializePeriod),
    };
}
