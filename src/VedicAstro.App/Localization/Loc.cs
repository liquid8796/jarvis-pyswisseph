using CommunityToolkit.Mvvm.ComponentModel;
using VedicAstro.Core.Domain;

namespace VedicAstro.App.Localization;

/// <summary>
/// Single source of truth for UI strings. XAML binds through the indexer
/// (<c>{Binding [Key], Source={x:Static loc:Loc.Instance}}</c>); switching the
/// language raises <c>Item[]</c> so every binding refreshes in place.
/// </summary>
public sealed class Loc : ObservableObject
{
    public static Loc Instance { get; } = new();

    private Loc() { }

    public AppLanguage Language { get; private set; } = AppLanguage.Vi;

    public string this[string key] => UiTexts.Get(key, Language);

    public void SetLanguage(AppLanguage language)
    {
        if (Language == language) return;
        Language = language;
        OnPropertyChanged("Item[]");
        OnPropertyChanged(nameof(Language));
    }
}

/// <summary>Bilingual UI string table (key → [vi, en]).</summary>
public static class UiTexts
{
    public static string Get(string key, AppLanguage lang)
    {
        if (!Table.TryGetValue(key, out var pair))
            return key;
        return lang == AppLanguage.Vi ? pair[0] : pair[1];
    }

    private static readonly Dictionary<string, string[]> Table = new()
    {
        ["AppTitle"] = ["Jarvis Pyswisseph — Lập lá số chiêm tinh Vệ Đà", "Jarvis Pyswisseph — Vedic Astrology Charts"],
        ["AppName"] = ["Jarvis Pyswisseph", "Jarvis Pyswisseph"],
        ["AppSubtitle"] = ["Lập lá số chiêm tinh Vệ Đà (Jyotish) — Swiss Ephemeris", "Vedic astrology chart calculator (Jyotish) — Swiss Ephemeris"],
        ["BirthInfo"] = ["THÔNG TIN SINH", "BIRTH DETAILS"],
        ["FullName"] = ["Họ và tên", "Full name"],
        ["GenderLabel"] = ["Giới tính", "Gender"],
        ["BirthDate"] = ["Ngày sinh (dd/MM/yyyy)", "Birth date (dd/MM/yyyy)"],
        ["BirthTime"] = ["Giờ sinh (HH:mm hoặc HH:mm:ss, 24h)", "Birth time (HH:mm or HH:mm:ss, 24h)"],
        ["BirthTimeHint"] = ["Giờ sinh càng chính xác thì Lagna và các nhà càng đúng.", "The more precise the birth time, the more accurate the Lagna and houses."],
        ["BirthPlace"] = ["NƠI SINH", "BIRTH PLACE"],
        ["Latitude"] = ["Vĩ độ", "Latitude"],
        ["Longitude"] = ["Kinh độ", "Longitude"],
        ["UtcOffset"] = ["UTC +", "UTC +"],
        ["Advanced"] = ["Tùy chọn nâng cao", "Advanced options"],
        ["AyanamsaLabel"] = ["Ayanamsa", "Ayanamsa"],
        ["NodeLabel"] = ["Nút Mặt Trăng (Rahu/Ketu)", "Lunar node (Rahu/Ketu)"],
        ["ComputeButton"] = ["✦  Lập Lá Số", "✦  Cast Chart"],
        ["EmptyTitle"] = ["Nhập thông tin sinh và bấm “Lập Lá Số”", "Enter birth details and press “Cast Chart”"],
        ["EmptyHint"] = ["Kết quả gồm lá số D1/D9, 16 varga, panchanga, Vimshottari dasha và file xuất cho AI luận giải.", "Results include D1/D9 charts, 16 vargas, panchanga, Vimshottari dasha and AI-ready export files."],
        ["ExportMd"] = ["⬇ Xuất Markdown", "⬇ Export Markdown"],
        ["ExportJson"] = ["⬇ Xuất JSON", "⬇ Export JSON"],
        ["CopyAi"] = ["🤖 Sao chép cho Fable 5", "🤖 Copy for Fable 5"],
        ["TabChart"] = ["Lá số", "Charts"],
        ["TabPlanets"] = ["Hành tinh", "Planets"],
        ["TabPanchanga"] = ["Panchanga", "Panchanga"],
        ["TabDasha"] = ["Vimshottari Dasha", "Vimshottari Dasha"],
        ["TabYoga"] = ["Yoga", "Yogas"],
        ["Summary"] = ["TÓM TẮT", "SUMMARY"],
        ["ColPlanet"] = ["Hành tinh", "Planet"],
        ["ColLongitude"] = ["Kinh độ", "Longitude"],
        ["ColSign"] = ["Cung", "Sign"],
        ["ColNakshatra"] = ["Nakshatra · Pada", "Nakshatra · Pada"],
        ["ColHouse"] = ["Nhà", "House"],
        ["ColStatus"] = ["Trạng thái", "Status"],
        ["ColDignity"] = ["Phẩm vị", "Dignity"],
        ["Footer"] = ["Vị trí hành tinh tính bằng Swiss Ephemeris · Hoàng đạo nirayana · Hệ nhà Whole Sign · Vimshottari 365.25 ngày/năm",
                      "Positions by Swiss Ephemeris · Nirayana zodiac · Whole Sign houses · Vimshottari year = 365.25 days"],
        ["BusyText"] = ["Đang tính toán thiên văn…", "Computing ephemeris…"],
        ["Lagna"] = ["Lagna", "Lagna"],
        ["LagnaLord"] = ["Chủ tinh Lagna", "Lagna lord"],
        ["MoonSign"] = ["Cung Mặt Trăng", "Moon sign"],
        ["JanmaNak"] = ["Janma Nakshatra", "Janma Nakshatra"],
        ["Tithi"] = ["Tithi", "Tithi"],
        ["Vara"] = ["Vara", "Vara"],
        ["Nakshatra"] = ["Nakshatra", "Nakshatra"],
        ["YogaRow"] = ["Yoga", "Yoga"],
        ["Karana"] = ["Karana", "Karana"],
        ["Sunrise"] = ["Mặt trời mọc / lặn", "Sunrise / sunset"],
        ["Balance"] = ["Cân bằng dasha lúc sinh", "Dasha balance at birth"],
        ["CurrentDasha"] = ["Dasha hiện tại", "Current dasha"],
        ["NowBadge"] = ["hiện tại", "now"],
        ["LordSuffix"] = ["chủ tinh", "lord"],
        ["PadaWord"] = ["pada", "pada"],
        ["StatusComputing"] = ["Đang tính toán lá số…", "Casting the chart…"],
        ["StatusDone"] = ["Đã lập lá số. Kiểm tra các thẻ kết quả và xuất file khi sẵn sàng.", "Chart is ready. Review the result tabs and export when ready."],
        ["StatusCopied"] = ["Đã sao chép toàn bộ lá số (kèm yêu cầu luận giải) vào clipboard — dán thẳng cho Fable 5.", "Full chart (with interpretation prompt) copied to clipboard — paste it straight into Fable 5."],
        ["StatusExported"] = ["Đã xuất", "Exported"],
        ["ErrPrefix"] = ["Lỗi tính toán", "Calculation error"],
        ["ErrDate"] = ["Ngày sinh không hợp lệ — nhập dạng dd/MM/yyyy, ví dụ 15/03/1995.", "Invalid birth date — use dd/MM/yyyy, e.g. 15/03/1995."],
        ["ErrTime"] = ["Giờ sinh không hợp lệ — nhập dạng HH:mm hoặc HH:mm:ss, ví dụ 08:30.", "Invalid birth time — use HH:mm or HH:mm:ss, e.g. 08:30."],
        ["ErrLat"] = ["Vĩ độ không hợp lệ (−90 đến 90).", "Invalid latitude (−90 to 90)."],
        ["ErrLon"] = ["Kinh độ không hợp lệ (−180 đến 180).", "Invalid longitude (−180 to 180)."],
        ["ErrOffset"] = ["Múi giờ UTC không hợp lệ (−14 đến 14, ví dụ 7 cho Việt Nam).", "Invalid UTC offset (−14 to 14, e.g. 7 for Vietnam)."],
        ["NoYogaTitle"] = ["Không phát hiện yoga", "No yoga detected"],
        ["NoYogaDesc"] = ["Bộ quy tắc hiện tại chưa nhận diện yoga nào trong lá số.", "The current rule set found no yoga in this chart."],
        ["RetroStatus"] = ["℞ nghịch hành", "℞ retrograde"],
        ["CombustStatus"] = ["thiêu đốt", "combust"],
        ["Unnamed"] = ["Không tên", "Unnamed"],
        ["CustomCity"] = ["— Tùy chỉnh —", "— Custom —"],
    };
}
