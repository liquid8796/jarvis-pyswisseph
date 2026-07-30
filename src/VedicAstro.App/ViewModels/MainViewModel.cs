using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VedicAstro.App.Services;
using VedicAstro.Core.Abstractions;
using VedicAstro.Core.Domain;
using VedicAstro.Core.Export;
using VedicAstro.Core.Reference;

namespace VedicAstro.App.ViewModels;

public sealed record CityPreset(string Name, double Latitude, double Longitude)
{
    public override string ToString() => Name;
}

public sealed record AyanamsaOption(string Label, AyanamsaType Value)
{
    public override string ToString() => Label;
}

public sealed record NodeOption(string Label, NodeType Value)
{
    public override string ToString() => Label;
}

public sealed partial class MainViewModel : ObservableObject
{
    private readonly IChartCalculator _calculator;
    private readonly MarkdownChartExporter _markdownExporter;
    private readonly JsonChartExporter _jsonExporter;
    private readonly IFileSaveService _fileSave;
    private readonly string _ephemerisSource;

    private ChartDocument? _document;

    public MainViewModel(
        IChartCalculator calculator,
        IEphemerisService ephemeris,
        MarkdownChartExporter markdownExporter,
        JsonChartExporter jsonExporter,
        IFileSaveService fileSave)
    {
        _calculator = calculator;
        _markdownExporter = markdownExporter;
        _jsonExporter = jsonExporter;
        _fileSave = fileSave;
        _ephemerisSource = ephemeris.SourceDescription;

        SelectedCity = Cities[0];
        SelectedAyanamsa = AyanamsaOptions[0];
        SelectedNode = NodeOptions[0];
    }

    // ----- Static choices -----

    public IReadOnlyList<CityPreset> Cities { get; } =
    [
        new("Hà Nội", 21.0285, 105.8542),
        new("TP. Hồ Chí Minh", 10.7769, 106.7009),
        new("Đà Nẵng", 16.0544, 108.2022),
        new("Hải Phòng", 20.8449, 106.6881),
        new("Cần Thơ", 10.0452, 105.7469),
        new("Huế", 16.4637, 107.5909),
        new("Nha Trang", 12.2388, 109.1967),
        new("Đà Lạt", 11.9404, 108.4583),
        new("Vinh", 18.6796, 105.6813),
        new("Quy Nhơn", 13.7757, 109.2237),
        new("Buôn Ma Thuột", 12.6667, 108.0500),
        new("Vũng Tàu", 10.3460, 107.0843),
        new("Thanh Hóa", 19.8067, 105.7852),
        new("Nam Định", 20.4388, 106.1621),
        new("— Tùy chỉnh —", 0, 0),
    ];

    public IReadOnlyList<AyanamsaOption> AyanamsaOptions { get; } =
        Enum.GetValues<AyanamsaType>()
            .Select(a => new AyanamsaOption(VedicNames.AyanamsaNames[(int)a], a))
            .ToList();

    public IReadOnlyList<NodeOption> NodeOptions { get; } =
        [new("Mean (trung bình — mặc định)", NodeType.Mean), new("True (thực)", NodeType.True)];

    public IReadOnlyList<string> Genders { get; } = ["Nam", "Nữ", "Khác"];

    // ----- Inputs -----

    [ObservableProperty] private string personName = "";
    [ObservableProperty] private string gender = "Nam";
    [ObservableProperty] private string birthDateText = "";
    [ObservableProperty] private string birthTimeText = "";
    [ObservableProperty] private CityPreset selectedCity = null!;
    [ObservableProperty] private string latitudeText = "21.0285";
    [ObservableProperty] private string longitudeText = "105.8542";
    [ObservableProperty] private string utcOffsetText = "7";
    [ObservableProperty] private AyanamsaOption selectedAyanamsa = null!;
    [ObservableProperty] private NodeOption selectedNode = null!;

    partial void OnSelectedCityChanged(CityPreset value)
    {
        if (value is null || value.Name.StartsWith('—'))
            return;
        LatitudeText = value.Latitude.ToString(CultureInfo.InvariantCulture);
        LongitudeText = value.Longitude.ToString(CultureInfo.InvariantCulture);
        UtcOffsetText = "7";
    }

    // ----- State & results -----

    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private bool hasResult;
    [ObservableProperty] private string statusMessage = "";
    [ObservableProperty] private bool statusIsError;

    [ObservableProperty] private ChartGridViewModel? d1Chart;
    [ObservableProperty] private ChartGridViewModel? d9Chart;
    [ObservableProperty] private string resultHeader = "";
    [ObservableProperty] private string currentDashaText = "";

    public string EphemerisSourceText => _ephemerisSource;

    public ObservableCollection<PlanetRowViewModel> PlanetRows { get; } = [];
    public ObservableCollection<InfoRow> SummaryRows { get; } = [];
    public ObservableCollection<InfoRow> PanchangaRows { get; } = [];
    public ObservableCollection<DashaNodeViewModel> DashaRoots { get; } = [];
    public ObservableCollection<InfoRow> YogaRows { get; } = [];

    // ----- Commands -----

    [RelayCommand]
    private async Task ComputeAsync()
    {
        if (!TryBuildBirthData(out var birth, out var error))
        {
            SetStatus(error, isError: true);
            return;
        }

        IsBusy = true;
        SetStatus("Đang tính toán lá số…", isError: false);
        try
        {
            var settings = new ChartSettings
            {
                Ayanamsa = SelectedAyanamsa.Value,
                NodeType = SelectedNode.Value,
            };
            var doc = await Task.Run(() => _calculator.Calculate(birth, settings));
            _document = doc;
            ApplyResult(doc);
            HasResult = true;
            SetStatus($"Đã lập lá số lúc {DateTime.Now:HH:mm:ss}. Kiểm tra các thẻ kết quả và xuất file khi sẵn sàng.", isError: false);
        }
        catch (Exception ex)
        {
            SetStatus($"Lỗi tính toán: {ex.Message}", isError: true);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void ExportMarkdown()
    {
        if (_document is null) return;
        var content = _markdownExporter.Export(_document);
        var path = _fileSave.SaveText(SuggestFileName(".md"), "Markdown (*.md)|*.md", content);
        if (path is not null)
            SetStatus($"Đã xuất Markdown: {path}", isError: false);
    }

    [RelayCommand]
    private void ExportJson()
    {
        if (_document is null) return;
        var content = _jsonExporter.Export(_document);
        var path = _fileSave.SaveText(SuggestFileName(".json"), "JSON (*.json)|*.json", content);
        if (path is not null)
            SetStatus($"Đã xuất JSON: {path}", isError: false);
    }

    [RelayCommand]
    private void CopyForAi()
    {
        if (_document is null) return;
        Clipboard.SetText(_markdownExporter.Export(_document));
        SetStatus("Đã sao chép toàn bộ lá số (kèm yêu cầu luận giải) vào clipboard — dán thẳng cho Fable 5.", isError: false);
    }

    // ----- Helpers -----

    public void LoadSampleData()
    {
        PersonName = "Nguyễn Văn A";
        Gender = "Nam";
        BirthDateText = "15/03/1995";
        BirthTimeText = "08:30";
        SelectedCity = Cities[0];
    }

    private void SetStatus(string message, bool isError)
    {
        StatusMessage = message;
        StatusIsError = isError;
    }

    private string SuggestFileName(string extension)
    {
        var name = string.IsNullOrWhiteSpace(PersonName) ? "LaSo" : PersonName.Trim();
        foreach (var c in Path.GetInvalidFileNameChars())
            name = name.Replace(c, '_');
        return $"LaSo_{name}_{_document!.Birth.LocalDateTime:yyyyMMdd_HHmm}{extension}";
    }

    private bool TryBuildBirthData(out BirthData birth, out string error)
    {
        birth = null!;
        error = "";

        if (!TryParseDate(BirthDateText, out var date))
        {
            error = "Ngày sinh không hợp lệ — nhập dạng dd/MM/yyyy, ví dụ 15/03/1995.";
            return false;
        }
        if (!TryParseTime(BirthTimeText, out var time))
        {
            error = "Giờ sinh không hợp lệ — nhập dạng HH:mm hoặc HH:mm:ss, ví dụ 08:30.";
            return false;
        }
        if (!TryParseDouble(LatitudeText, out var lat) || lat is < -90 or > 90)
        {
            error = "Vĩ độ không hợp lệ (−90 đến 90).";
            return false;
        }
        if (!TryParseDouble(LongitudeText, out var lon) || lon is < -180 or > 180)
        {
            error = "Kinh độ không hợp lệ (−180 đến 180).";
            return false;
        }
        if (!TryParseDouble(UtcOffsetText, out var offset) || offset is < -14 or > 14)
        {
            error = "Múi giờ UTC không hợp lệ (−14 đến 14, ví dụ 7 cho Việt Nam).";
            return false;
        }

        var cityName = SelectedCity is { } c && !c.Name.StartsWith('—') ? c.Name : "Tùy chỉnh";
        birth = new BirthData(
            string.IsNullOrWhiteSpace(PersonName) ? "Không tên" : PersonName.Trim(),
            Gender,
            date + time,
            TimeSpan.FromHours(offset),
            new GeoLocation(cityName, lat, lon));
        return true;
    }

    private static bool TryParseDate(string text, out DateTime date) =>
        DateTime.TryParseExact(text?.Trim(), ["dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd"],
            CultureInfo.InvariantCulture, DateTimeStyles.None, out date);

    private static bool TryParseTime(string text, out TimeSpan time)
    {
        time = default;
        var parts = (text ?? "").Trim().Split(':');
        if (parts.Length is < 2 or > 3) return false;
        if (!int.TryParse(parts[0], out var h) || h is < 0 or > 23) return false;
        if (!int.TryParse(parts[1], out var m) || m is < 0 or > 59) return false;
        var s = 0;
        if (parts.Length == 3 && (!int.TryParse(parts[2], out s) || s is < 0 or > 59)) return false;
        time = new TimeSpan(h, m, s);
        return true;
    }

    /// <summary>Accepts both "21.02" and "21,02" regardless of OS culture.</summary>
    private static bool TryParseDouble(string text, out double value) =>
        double.TryParse((text ?? "").Trim().Replace(',', '.'),
            NumberStyles.Float, CultureInfo.InvariantCulture, out value);

    private void ApplyResult(ChartDocument doc)
    {
        D1Chart = ChartGridViewModel.FromDocument(doc, VargaType.D1);
        D9Chart = ChartGridViewModel.FromDocument(doc, VargaType.D9);

        ResultHeader = $"{doc.Birth.PersonName} — {doc.Birth.LocalDateTime:dd/MM/yyyy HH:mm} — {doc.Birth.Location.Name}";

        PlanetRows.Clear();
        foreach (var p in doc.Planets)
            PlanetRows.Add(PlanetRowViewModel.From(p));

        SummaryRows.Clear();
        var asc = doc.Ascendant;
        var moon = doc.Get(Planet.Moon);
        SummaryRows.Add(new InfoRow("Lagna", $"{VedicNames.NameOf(asc.Sign)} {AngleUtil.ToSignDms(asc.Longitude)}"));
        SummaryRows.Add(new InfoRow("Chủ tinh Lagna", VedicNames.NameOf(VedicNames.SignLords[(int)asc.Sign])));
        SummaryRows.Add(new InfoRow("Cung Mặt Trăng", VedicNames.NameOf(moon.Sign)));
        SummaryRows.Add(new InfoRow("Janma Nakshatra", $"{VedicNames.Nakshatras[moon.NakshatraIndex]} · pada {moon.Pada}"));
        SummaryRows.Add(new InfoRow("Ayanamsa", $"{VedicNames.AyanamsaNames[(int)doc.Settings.Ayanamsa]} = {AngleUtil.ToDms(doc.AyanamsaDegrees)}"));

        PanchangaRows.Clear();
        var p5 = doc.Panchanga;
        PanchangaRows.Add(new InfoRow("Tithi", $"{p5.TithiName} ({p5.TithiNumber}/30) — {p5.Paksha}"));
        PanchangaRows.Add(new InfoRow("Vara", p5.VaraName));
        PanchangaRows.Add(new InfoRow("Nakshatra", $"{p5.NakshatraName} · pada {p5.NakshatraPada} · chủ tinh {VedicNames.NameOf(p5.NakshatraLord)}"));
        PanchangaRows.Add(new InfoRow("Yoga", p5.YogaName));
        PanchangaRows.Add(new InfoRow("Karana", p5.KaranaName));
        if (p5.SunriseLocal is not null)
            PanchangaRows.Add(new InfoRow("Mặt trời mọc / lặn", $"{p5.SunriseLocal:HH:mm:ss} / {p5.SunsetLocal:HH:mm:ss}"));
        PanchangaRows.Add(new InfoRow("Cân bằng dasha lúc sinh", doc.DashaBalanceText));

        var now = DateTime.Now;
        var chain = MarkdownChartExporter.FindCurrentChain(doc.Dashas, now);
        var chainSet = chain.ToHashSet();
        CurrentDashaText = chain.Count > 0
            ? $"Dasha hiện tại ({now:dd/MM/yyyy}): {string.Join("  →  ", chain.Select(x => VedicNames.NameOf(x.Lord)))}"
            : "";

        DashaRoots.Clear();
        foreach (var maha in doc.Dashas)
            DashaRoots.Add(DashaNodeViewModel.From(maha, chainSet));

        YogaRows.Clear();
        if (doc.Yogas.Count == 0)
            YogaRows.Add(new InfoRow("Không phát hiện yoga", "Bộ quy tắc hiện tại chưa nhận diện yoga nào trong lá số."));
        foreach (var y in doc.Yogas)
            YogaRows.Add(new InfoRow(y.Name, y.Description));
    }
}
