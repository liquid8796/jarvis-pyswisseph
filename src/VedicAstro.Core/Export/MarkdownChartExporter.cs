using System.Globalization;
using System.Text;
using VedicAstro.Core.Abstractions;
using VedicAstro.Core.Domain;
using VedicAstro.Core.Reference;

namespace VedicAstro.Core.Export;

/// <summary>
/// Renders the chart as structured Vietnamese Markdown, optimised as input for an
/// LLM astrologer: every value the interpretation needs is spelled out explicitly.
/// </summary>
public sealed class MarkdownChartExporter : IChartExporter
{
    public string FormatName => "Markdown (cho AI luận giải)";
    public string FileExtension => ".md";

    public string Export(ChartDocument doc, ExportOptions? options = null)
    {
        options ??= new ExportOptions();
        var now = options.CurrentInstant ?? DateTime.Now;
        var sb = new StringBuilder(32 * 1024);
        var ci = CultureInfo.InvariantCulture;

        var b = doc.Birth;
        sb.AppendLine("# LÁ SỐ CHIÊM TINH VỆ ĐÀ (JYOTISH / VEDIC ASTROLOGY)");
        sb.AppendLine();
        sb.AppendLine($"- **Sinh chủ:** {b.PersonName}" + (string.IsNullOrWhiteSpace(b.Gender) ? "" : $" ({b.Gender})"));
        sb.AppendLine($"- **Ngày giờ sinh (địa phương):** {b.LocalDateTime:yyyy-MM-dd HH:mm:ss} (UTC{FormatOffset(b.UtcOffset)})");
        sb.AppendLine($"- **Nơi sinh:** {b.Location}");
        sb.AppendLine($"- **Hoàng đạo:** Nirayana (sidereal) — Ayanamsa {VedicNames.AyanamsaNames[(int)doc.Settings.Ayanamsa]} = {AngleUtil.ToDms(doc.AyanamsaDegrees)}");
        sb.AppendLine($"- **Nút Mặt Trăng:** {(doc.Settings.NodeType == NodeType.Mean ? "Mean (trung bình)" : "True (thực)")} — **Hệ nhà:** Whole Sign (nguyên cung)");
        sb.AppendLine($"- **Julian Day (UT):** {doc.JulianDayUt.ToString("F6", ci)} — **Nguồn ephemeris:** {doc.EphemerisSource}");
        sb.AppendLine($"- **Tạo bởi:** VedicAstro Studio v{doc.ToolVersion} lúc {doc.GeneratedAtUtc:yyyy-MM-dd HH:mm} UTC");
        sb.AppendLine();

        AppendPanchanga(sb, doc);
        AppendKeyPoints(sb, doc);
        AppendPlanetTable(sb, doc);
        AppendHouses(sb, doc);
        AppendNavamsa(sb, doc);
        AppendShodasavarga(sb, doc);
        AppendDashas(sb, doc, now);
        AppendYogas(sb, doc);

        if (options.IncludeInterpretationPrompt)
            AppendInterpretationPrompt(sb, doc);

        return sb.ToString();
    }

    private static void AppendPanchanga(StringBuilder sb, ChartDocument doc)
    {
        var p = doc.Panchanga;
        sb.AppendLine("## 1. PANCHANGA (ngũ chi của thời điểm sinh)");
        sb.AppendLine();
        sb.AppendLine($"- **Tithi:** {p.TithiName} (số {p.TithiNumber}/30) — Paksha: {p.Paksha}");
        sb.AppendLine($"- **Vara (thứ):** {p.VaraName}");
        sb.AppendLine($"- **Nakshatra (sao Mặt Trăng):** {p.NakshatraName}, pada {p.NakshatraPada} — chủ tinh {VedicNames.NameOf(p.NakshatraLord)}");
        sb.AppendLine($"- **Yoga:** {p.YogaName} ({p.YogaIndex + 1}/27)");
        sb.AppendLine($"- **Karana:** {p.KaranaName}");
        if (p.SunriseLocal is not null)
            sb.AppendLine($"- **Mặt trời mọc/lặn (địa phương):** {p.SunriseLocal:HH:mm:ss} / {p.SunsetLocal:HH:mm:ss}");
        sb.AppendLine();
    }

    private static void AppendKeyPoints(StringBuilder sb, ChartDocument doc)
    {
        var asc = doc.Ascendant;
        var ascLord = VedicNames.SignLords[(int)asc.Sign];
        var ascLordPos = doc.Get(ascLord);
        var moon = doc.Get(Planet.Moon);
        var sun = doc.Get(Planet.Sun);

        sb.AppendLine("## 2. LAGNA VÀ CÁC ĐIỂM CHÍNH");
        sb.AppendLine();
        sb.AppendLine($"- **Lagna (Ascendant):** {VedicNames.NameOf(asc.Sign)} {AngleUtil.ToSignDms(asc.Longitude)} — nakshatra {VedicNames.Nakshatras[asc.NakshatraIndex]} pada {asc.Pada}");
        sb.AppendLine($"- **Chủ tinh Lagna:** {VedicNames.NameOf(ascLord)} — đóng tại {VedicNames.NameOf(ascLordPos.Sign)} (nhà {ascLordPos.House})");
        sb.AppendLine($"- **Cung Mặt Trăng (Rasi / Janma Rashi):** {VedicNames.NameOf(moon.Sign)}");
        sb.AppendLine($"- **Janma Nakshatra:** {VedicNames.Nakshatras[moon.NakshatraIndex]} pada {moon.Pada}");
        sb.AppendLine($"- **Cung Mặt Trời:** {VedicNames.NameOf(sun.Sign)}");
        sb.AppendLine();
    }

    private static void AppendPlanetTable(StringBuilder sb, ChartDocument doc)
    {
        sb.AppendLine("## 3. VỊ TRÍ HÀNH TINH — LÁ SỐ D1 (RASI)");
        sb.AppendLine();
        sb.AppendLine("| Hành tinh | Kinh độ nirayana | Cung | Nakshatra (pada) | Nhà | Trạng thái | Phẩm vị |");
        sb.AppendLine("|---|---|---|---|---|---|---|");
        foreach (var p in doc.Planets)
        {
            var status = new List<string>();
            if (p.IsRetrograde) status.Add("Nghịch hành ℞");
            if (p.IsCombust) status.Add("Thiêu đốt (combust)");
            var statusText = status.Count > 0 ? string.Join(", ", status) : "—";

            sb.AppendLine(
                $"| {VedicNames.NameOf(p.Planet)} " +
                $"| {AngleUtil.ToDms(p.Longitude)} " +
                $"| {VedicNames.NameOf(p.Sign)} {AngleUtil.ToSignDms(p.Longitude)} " +
                $"| {VedicNames.Nakshatras[p.NakshatraIndex]} ({p.Pada}) " +
                $"| {p.House} " +
                $"| {statusText} " +
                $"| {VedicNames.DignityVn[(int)p.Dignity]} |");
        }
        sb.AppendLine();
    }

    private static void AppendHouses(StringBuilder sb, ChartDocument doc)
    {
        sb.AppendLine("## 4. 12 NHÀ (WHOLE SIGN) — CHỦ TINH VÀ HÀNH TINH TRÚ ĐÓNG");
        sb.AppendLine();
        var ascSignIndex = (int)doc.Ascendant.Sign;
        for (var house = 1; house <= 12; house++)
        {
            var sign = (ZodiacSign)((ascSignIndex + house - 1) % 12);
            var lord = VedicNames.SignLords[(int)sign];
            var lordPos = doc.Get(lord);
            var occupants = doc.Planets.Where(p => p.House == house).Select(p => VedicNames.NameOf(p.Planet)).ToList();
            var occupantText = occupants.Count > 0 ? string.Join(", ", occupants) : "trống";

            sb.AppendLine($"- **Nhà {house}** — {VedicNames.NameOf(sign)}; chủ tinh {VedicNames.NameOf(lord)} đóng nhà {lordPos.House}; hành tinh: {occupantText}");
        }
        sb.AppendLine();
    }

    private static void AppendNavamsa(StringBuilder sb, ChartDocument doc)
    {
        var d9 = doc.GetVarga(VargaType.D9);
        sb.AppendLine("## 5. NAVAMSA (D9)");
        sb.AppendLine();
        sb.AppendLine($"- **Lagna D9:** {VedicNames.NameOf(d9.Ascendant)}");
        foreach (var (planet, sign) in d9.Placements)
        {
            var d1Sign = doc.Get(planet).Sign;
            var vargottama = d1Sign == sign ? " — **Vargottama** (D1 = D9)" : "";
            sb.AppendLine($"- {VedicNames.NameOf(planet)}: {VedicNames.NameOf(sign)}{vargottama}");
        }
        sb.AppendLine();
    }

    private static void AppendShodasavarga(StringBuilder sb, ChartDocument doc)
    {
        sb.AppendLine("## 6. SHODASAVARGA — 16 LÁ SỐ CHIA (ký hiệu cung: Ar Ta Ge Cn Le Vi Li Sc Sg Cp Aq Pi)");
        sb.AppendLine();
        sb.Append("| Điểm |");
        foreach (var v in doc.Vargas) sb.Append($" {v.Type} |");
        sb.AppendLine();
        sb.Append("|---|");
        foreach (var _ in doc.Vargas) sb.Append("---|");
        sb.AppendLine();

        sb.Append("| Lagna |");
        foreach (var v in doc.Vargas) sb.Append($" {VedicNames.SignAbbrev[(int)v.Ascendant]} |");
        sb.AppendLine();

        foreach (var planet in Enum.GetValues<Planet>())
        {
            sb.Append($"| {VedicNames.PlanetSanskrit[(int)planet]} |");
            foreach (var v in doc.Vargas)
                sb.Append($" {VedicNames.SignAbbrev[(int)v.Placements[planet]]} |");
            sb.AppendLine();
        }

        sb.AppendLine();
        sb.AppendLine("Chú thích vai trò từng varga:");
        foreach (var v in doc.Vargas)
            sb.AppendLine($"- **{v.Type}**: {VedicNames.VargaNames[v.Type]}");
        sb.AppendLine();
    }

    private static void AppendDashas(StringBuilder sb, ChartDocument doc, DateTime now)
    {
        sb.AppendLine("## 7. VIMSHOTTARI DASHA");
        sb.AppendLine();
        sb.AppendLine($"- **Cân bằng dasha lúc sinh:** {doc.DashaBalanceText}");

        var current = FindCurrentChain(doc.Dashas, now);
        if (current.Count > 0)
        {
            var chain = string.Join(" → ", current.Select(p => VedicNames.NameOf(p.Lord)));
            sb.AppendLine($"- **Dasha hiện tại ({now:yyyy-MM-dd}):** {chain}");
            var deepest = current[^1];
            sb.AppendLine($"  - Giai đoạn hiện hành: {deepest.Start:yyyy-MM-dd} → {deepest.End:yyyy-MM-dd}");
        }
        sb.AppendLine();
        sb.AppendLine("### Toàn bộ Mahadasha và Antardasha");
        sb.AppendLine();
        foreach (var maha in doc.Dashas)
        {
            sb.AppendLine($"- **{VedicNames.NameOf(maha.Lord)} Mahadasha**: {maha.Start:yyyy-MM-dd} → {maha.End:yyyy-MM-dd}");
            foreach (var antar in maha.SubPeriods)
                sb.AppendLine($"  - {VedicNames.NameOf(antar.Lord)}: {antar.Start:yyyy-MM-dd} → {antar.End:yyyy-MM-dd}");
        }
        sb.AppendLine();
    }

    private static void AppendYogas(StringBuilder sb, ChartDocument doc)
    {
        sb.AppendLine("## 8. YOGA PHÁT HIỆN TỰ ĐỘNG");
        sb.AppendLine();
        if (doc.Yogas.Count == 0)
        {
            sb.AppendLine("Không phát hiện yoga nào trong bộ quy tắc hiện tại.");
        }
        else
        {
            foreach (var y in doc.Yogas)
                sb.AppendLine($"- **{y.Name}**: {y.Description}");
        }
        sb.AppendLine();
        sb.AppendLine("> Lưu ý: danh sách yoga chỉ mang tính gợi ý từ quy tắc đơn giản; khi luận giải cần thẩm định lại đầy đủ điều kiện thành lập và hủy yoga.");
        sb.AppendLine();
    }

    private static void AppendInterpretationPrompt(StringBuilder sb, ChartDocument doc)
    {
        sb.AppendLine("---");
        sb.AppendLine();
        sb.AppendLine("## 9. YÊU CẦU LUẬN GIẢI (dành cho AI)");
        sb.AppendLine();
        sb.AppendLine("Bạn là một chuyên gia chiêm tinh Vệ Đà (Jyotish) giàu kinh nghiệm, am hiểu Parashara. " +
                      "Toàn bộ dữ liệu lá số phía trên đã được tính chính xác bằng Swiss Ephemeris — " +
                      "KHÔNG cần tính lại, chỉ luận giải dựa trên dữ liệu đã cho.");
        sb.AppendLine();
        sb.AppendLine("Hãy luận giải chi tiết bằng tiếng Việt, trình bày mạch lạc theo cấu trúc:");
        sb.AppendLine();
        sb.AppendLine("1. **Tổng quan lá số** — phẩm chất Lagna, chủ tinh Lagna, sức mạnh tổng thể; Janma Nakshatra và ý nghĩa.");
        sb.AppendLine("2. **Tính cách và tư duy** — Mặt Trăng, Mặt Trời, Sao Thủy; nhà 1 và các ảnh hưởng lên nó.");
        sb.AppendLine("3. **Học vấn và sự nghiệp** — nhà 4, 5, 9, 10; D10; chủ tinh nhà 10; Saraswati/Budhaditya nếu có.");
        sb.AppendLine("4. **Tài chính** — nhà 2, 11; D2 (Hora); các dhana yoga nếu nhận diện được.");
        sb.AppendLine("5. **Hôn nhân và các mối quan hệ** — nhà 7, Sao Kim/Sao Mộc, D9 (Navamsa), vargottama nếu có.");
        sb.AppendLine("6. **Sức khỏe** — nhà 6, 8, 12; hành tinh hãm/thiêu đốt; D30 nếu cần.");
        sb.AppendLine("7. **Phân tích Dasha** — giai đoạn Mahadasha/Antardasha hiện tại và 2–3 giai đoạn kế tiếp: chủ đề chính, cơ hội, thách thức kèm mốc thời gian cụ thể.");
        sb.AppendLine("8. **Điểm mạnh – điểm yếu nổi bật** và các yoga quan trọng (kể cả yoga chưa được liệt kê tự động nếu bạn nhận ra từ dữ liệu).");
        sb.AppendLine("9. **Khuyến nghị** — phương hướng phát huy điểm mạnh, hóa giải điểm yếu (thực tiễn, không mê tín).");
        sb.AppendLine();
        sb.AppendLine("Nguyên tắc: bám sát dữ liệu (cung, nhà, phẩm vị, dasha đã cho); nêu rõ căn cứ cho mỗi nhận định; " +
                      "khi các yếu tố mâu thuẫn thì phân tích cả hai chiều; tránh khẳng định tuyệt đối về sinh tử, bệnh hiểm nghèo.");
    }

    public static List<DashaPeriod> FindCurrentChain(IReadOnlyList<DashaPeriod> periods, DateTime instant)
    {
        var chain = new List<DashaPeriod>();
        var level = periods;
        while (true)
        {
            var hit = level.FirstOrDefault(p => p.Contains(instant));
            if (hit is null) break;
            chain.Add(hit);
            if (hit.SubPeriods.Count == 0) break;
            level = hit.SubPeriods;
        }
        return chain;
    }

    private static string FormatOffset(TimeSpan offset)
    {
        var sign = offset < TimeSpan.Zero ? "-" : "+";
        return $"{sign}{Math.Abs(offset.Hours):00}:{Math.Abs(offset.Minutes):00}";
    }
}
