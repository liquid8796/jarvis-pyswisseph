using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VedicAstro.App.Localization;
using VedicAstro.App.Services;
using VedicAstro.Core.Abstractions;
using VedicAstro.Core.Domain;
using VedicAstro.Core.Export;
using VedicAstro.Core.Reference;

namespace VedicAstro.App.ViewModels;

public sealed record CityPreset(string Name, double Latitude, double Longitude, bool IsCustom = false)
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

public sealed record LanguageOption(string Label, AppLanguage Value)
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

    private AppLanguage Lang => SelectedLanguage.Value;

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

        selectedLanguage = LanguageOptions[0];
        SelectedCity = Cities[0];
        SelectedAyanamsa = AyanamsaOptions[0];
        SelectedNode = NodeOptions[0];
        RebuildGenders(keepIndex: 0);
    }

    // ----- Static choices -----

    public IReadOnlyList<LanguageOption> LanguageOptions { get; } =
        [new("Tiếng Việt", AppLanguage.Vi), new("English", AppLanguage.En)];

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
        new("— Custom —", 0, 0, IsCustom: true),
    ];

    public IReadOnlyList<AyanamsaOption> AyanamsaOptions { get; } =
        Enum.GetValues<AyanamsaType>()
            .Select(a => new AyanamsaOption(VedicNames.AyanamsaNames[(int)a], a))
            .ToList();

    public IReadOnlyList<NodeOption> NodeOptions { get; } =
        [new("Mean", NodeType.Mean), new("True", NodeType.True)];

    public ObservableCollection<string> Genders { get; } = [];

    // ----- Inputs -----

    [ObservableProperty] private string personName = "";
    [ObservableProperty] private string gender = "";
    [ObservableProperty] private string birthDateText = "";
    [ObservableProperty] private string birthTimeText = "";
    [ObservableProperty] private CityPreset selectedCity = null!;
    [ObservableProperty] private string latitudeText = "21.0285";
    [ObservableProperty] private string longitudeText = "105.8542";
    [ObservableProperty] private string utcOffsetText = "7";
    [ObservableProperty] private AyanamsaOption selectedAyanamsa = null!;
    [ObservableProperty] private NodeOption selectedNode = null!;
    [ObservableProperty] private LanguageOption selectedLanguage;

    partial void OnSelectedCityChanged(CityPreset value)
    {
        if (value is null || value.IsCustom)
            return;
        LatitudeText = value.Latitude.ToString(CultureInfo.InvariantCulture);
        LongitudeText = value.Longitude.ToString(CultureInfo.InvariantCulture);
        UtcOffsetText = "7";
    }

    partial void OnSelectedLanguageChanged(LanguageOption value)
    {
        Loc.Instance.SetLanguage(value.Value);
        RebuildGenders(keepIndex: Math.Max(0, Genders.IndexOf(Gender)));
        if (_document is not null)
            ApplyResult(_document);
        StatusMessage = "";
    }

    private void RebuildGenders(int keepIndex)
    {
        Genders.Clear();
        var items = Lang == AppLanguage.Vi
            ? new[] { "Nam", "Nữ", "Khác" }
            : ["Male", "Female", "Other"];
        foreach (var g in items) Genders.Add(g);
        Gender = Genders[Math.Min(keepIndex, Genders.Count - 1)];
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
        SetStatus(L("StatusComputing"), isError: false);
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
            SetStatus(L("StatusDone"), isError: false);
        }
        catch (Exception ex)
        {
            SetStatus($"{L("ErrPrefix")}: {ex.Message}", isError: true);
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
        var content = _markdownExporter.Export(_document, new ExportOptions { Language = Lang });
        var path = _fileSave.SaveText(SuggestFileName(".md"), "Markdown (*.md)|*.md", content);
        if (path is not null)
            SetStatus($"{L("StatusExported")}: {path}", isError: false);
    }

    [RelayCommand]
    private void ExportJson()
    {
        if (_document is null) return;
        var content = _jsonExporter.Export(_document, new ExportOptions { Language = Lang });
        var path = _fileSave.SaveText(SuggestFileName(".json"), "JSON (*.json)|*.json", content);
        if (path is not null)
            SetStatus($"{L("StatusExported")}: {path}", isError: false);
    }

    [RelayCommand]
    private void CopyForAi()
    {
        if (_document is null) return;
        Clipboard.SetText(_markdownExporter.Export(_document, new ExportOptions { Language = Lang }));
        SetStatus(L("StatusCopied"), isError: false);
    }

    // ----- Helpers -----

    private static string L(string key) => UiTexts.Get(key, Loc.Instance.Language);

    public void LoadSampleData()
    {
        PersonName = "Nguyễn Văn A";
        Gender = Genders[0];
        BirthDateText = "15/03/1995";
        BirthTimeText = "08:30";
        SelectedCity = Cities[0];
    }

    /// <summary>Used by smoke mode to verify both languages end-to-end.</summary>
    public void SwitchLanguage(AppLanguage lang) =>
        SelectedLanguage = LanguageOptions.First(o => o.Value == lang);

    private void SetStatus(string message, bool isError)
    {
        StatusMessage = message;
        StatusIsError = isError;
    }

    private string SuggestFileName(string extension)
    {
        var name = string.IsNullOrWhiteSpace(PersonName) ? "Chart" : PersonName.Trim();
        foreach (var c in Path.GetInvalidFileNameChars())
            name = name.Replace(c, '_');
        return $"JarvisPyswisseph_{name}_{_document!.Birth.LocalDateTime:yyyyMMdd_HHmm}{extension}";
    }

    private bool TryBuildBirthData(out BirthData birth, out string error)
    {
        birth = null!;
        error = "";

        if (!TryParseDate(BirthDateText, out var date))
        {
            error = L("ErrDate");
            return false;
        }
        if (!TryParseTime(BirthTimeText, out var time))
        {
            error = L("ErrTime");
            return false;
        }
        if (!TryParseDouble(LatitudeText, out var lat) || lat is < -90 or > 90)
        {
            error = L("ErrLat");
            return false;
        }
        if (!TryParseDouble(LongitudeText, out var lon) || lon is < -180 or > 180)
        {
            error = L("ErrLon");
            return false;
        }
        if (!TryParseDouble(UtcOffsetText, out var offset) || offset is < -14 or > 14)
        {
            error = L("ErrOffset");
            return false;
        }

        var cityName = SelectedCity is { IsCustom: false } c ? c.Name : L("CustomCity");
        birth = new BirthData(
            string.IsNullOrWhiteSpace(PersonName) ? L("Unnamed") : PersonName.Trim(),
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
        var lang = Lang;

        D1Chart = ChartGridViewModel.FromDocument(doc, VargaType.D1, lang);
        D9Chart = ChartGridViewModel.FromDocument(doc, VargaType.D9, lang);

        ResultHeader = $"{doc.Birth.PersonName} — {doc.Birth.LocalDateTime:dd/MM/yyyy HH:mm} — {doc.Birth.Location.Name}";

        PlanetRows.Clear();
        foreach (var p in doc.Planets)
            PlanetRows.Add(PlanetRowViewModel.From(p, lang));

        SummaryRows.Clear();
        var asc = doc.Ascendant;
        var moon = doc.Get(Planet.Moon);
        SummaryRows.Add(new InfoRow(L("Lagna"), $"{Localize.Sign(asc.Sign, lang)} {AngleUtil.ToSignDms(asc.Longitude)}"));
        SummaryRows.Add(new InfoRow(L("LagnaLord"), Localize.Planet(VedicNames.SignLords[(int)asc.Sign], lang)));
        SummaryRows.Add(new InfoRow(L("MoonSign"), Localize.Sign(moon.Sign, lang)));
        SummaryRows.Add(new InfoRow(L("JanmaNak"), $"{VedicNames.Nakshatras[moon.NakshatraIndex]} · {L("PadaWord")} {moon.Pada}"));
        SummaryRows.Add(new InfoRow("Ayanamsa", $"{VedicNames.AyanamsaNames[(int)doc.Settings.Ayanamsa]} = {AngleUtil.ToDms(doc.AyanamsaDegrees)}"));

        PanchangaRows.Clear();
        var p5 = doc.Panchanga;
        PanchangaRows.Add(new InfoRow(L("Tithi"),
            $"{Localize.Tithi(p5.TithiNumber, lang)} ({p5.TithiNumber}/30) — {Localize.Paksha(p5.IsShuklaPaksha, lang)}"));
        PanchangaRows.Add(new InfoRow(L("Vara"), Localize.Vara(p5.VaraIndex, lang)));
        PanchangaRows.Add(new InfoRow(L("Nakshatra"),
            $"{VedicNames.Nakshatras[p5.NakshatraIndex]} · {L("PadaWord")} {p5.NakshatraPada} · {L("LordSuffix")} {Localize.Planet(p5.NakshatraLord, lang)}"));
        PanchangaRows.Add(new InfoRow(L("YogaRow"), VedicNames.YogaNames[p5.YogaIndex]));
        PanchangaRows.Add(new InfoRow(L("Karana"), VedicNames.KaranaName(p5.KaranaIndex)));
        if (p5.SunriseLocal is not null)
            PanchangaRows.Add(new InfoRow(L("Sunrise"), $"{p5.SunriseLocal:HH:mm:ss} / {p5.SunsetLocal:HH:mm:ss}"));
        PanchangaRows.Add(new InfoRow(L("Balance"), Localize.Balance(doc.DashaBalanceLord, doc.DashaBalanceYears, lang)));

        var now = DateTime.Now;
        var chain = MarkdownChartExporter.FindCurrentChain(doc.Dashas, now);
        var chainSet = chain.ToHashSet();
        CurrentDashaText = chain.Count > 0
            ? $"{L("CurrentDasha")} ({now:dd/MM/yyyy}): {string.Join("  →  ", chain.Select(x => Localize.Planet(x.Lord, lang)))}"
            : "";

        DashaRoots.Clear();
        foreach (var maha in doc.Dashas)
            DashaRoots.Add(DashaNodeViewModel.From(maha, chainSet, lang));

        YogaRows.Clear();
        if (doc.Yogas.Count == 0)
            YogaRows.Add(new InfoRow(L("NoYogaTitle"), L("NoYogaDesc")));
        foreach (var y in doc.Yogas)
            YogaRows.Add(new InfoRow(y.Name, y.Description(lang)));
    }
}
