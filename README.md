<p align="center">
  <img src="src/VedicAstro.App/Assets/logo-256.png" width="96" alt="Jarvis Pyswisseph logo" />
</p>

# Jarvis Pyswisseph

Ứng dụng Windows (WPF, .NET 10) lập lá số **chiêm tinh Vệ Đà (Jyotish)** với độ chính xác thiên văn tối đa, giao diện **song ngữ Việt/Anh**, và xuất file Markdown/JSON được thiết kế riêng để đưa cho **AI (Fable 5)** luận giải.

*A Windows (WPF, .NET 10) Vedic astrology (Jyotish) chart calculator with maximum astronomical accuracy, a bilingual Vietnamese/English UI, and Markdown/JSON exports purpose-built for AI interpretation. Web version: [jarvis-pyswisseph-web](https://github.com/liquid8796/jarvis-pyswisseph-web).*

![.NET 10](https://img.shields.io/badge/.NET-10.0-blueviolet) ![Windows 10/11](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4) ![Tests](https://img.shields.io/badge/tests-58%20passed-brightgreen)

## Tính năng

- **Lá số D1 (Rasi) + D9 (Navamsa)** vẽ theo phong cách Nam Ấn, đánh dấu Lagna, nghịch hành, Rahu/Ketu.
- **Shodasavarga** — đủ 16 lá số chia (D1…D60) theo quy tắc Parashara.
- **Panchanga**: Tithi, Vara (theo mặt trời mọc thực tế), Nakshatra, Yoga, Karana, giờ mọc/lặn.
- **Vimshottari Dasha** 3 cấp (Maha → Antar → Pratyantar), tự đánh dấu giai đoạn hiện tại.
- **Phẩm vị** (vượng/hãm/moolatrikona/bản cung/bạn-địch), **thiêu đốt**, **nghịch hành**, nhà whole-sign.
- **Phát hiện yoga** cơ bản (Gajakesari, Budhaditya, Chandra-Mangala, Pancha Mahapurusha, Kemadruma) — mở rộng được.
- **Xuất file cho AI luận giải**: Markdown (kèm sẵn prompt yêu cầu luận giải) hoặc JSON (schema ổn định); nút *"Sao chép cho Fable 5"* đưa thẳng vào clipboard.
- **Song ngữ Việt/Anh** — đổi ngôn ngữ ngay trên header, toàn bộ UI và file xuất đổi theo tức thì, không cần khởi động lại.
- Tùy chọn ayanamsa (Lahiri mặc định, Raman, KP, True Chitrapaksha) và nút Mặt Trăng Mean/True.

## Độ chính xác

- Vị trí hành tinh tính bằng **Swiss Ephemeris** (bản .NET `SwissEphNet`) — chuẩn tham chiếu của mọi phần mềm Jyotish chuyên nghiệp (JHora, Parashara's Light…).
- Kèm sẵn tệp dữ liệu gốc `sepl_18.se1`, `semo_18.se1` (AstroDienst, giai đoạn 1800–2399) trong thư mục `ephe/`; nếu thiếu file sẽ tự chuyển sang lý thuyết Moshier (sai số < 0.1″ — vẫn vượt xa nhu cầu chiêm tinh).
- Bộ **58 unit/integration test** đối chiếu giá trị vàng: ayanamsa Lahiri tại J2000 ≈ 23°51′, quy tắc navamsa/hora/trimsamsa kinh điển, chu kỳ 120 năm Vimshottari, Ketu đối xứng Rahu tuyệt đối, giờ mặt trời mọc Hà Nội…

## Cấu trúc solution

```
VedicAstro.slnx            # Solution định dạng mới, mở trực tiếp bằng Visual Studio 2026
├─ src/VedicAstro.Core     # Thư viện tính toán thuần (không phụ thuộc UI)
│  ├─ Domain/              # Model bất biến: BirthData, ChartDocument, PlanetPosition…
│  ├─ Abstractions/        # Interface: IEphemerisService, IChartCalculator, IYogaRule, IChartExporter…
│  ├─ Services/            # SwissEphemerisService (Adapter), ChartCalculator (Facade),
│  │                       # VargaCalculator, VimshottariDashaCalculator, PanchangaCalculator,
│  │                       # DignityEvaluator, Yogas/ (Strategy)
│  ├─ Export/              # MarkdownChartExporter, JsonChartExporter (Strategy)
│  └─ Reference/           # VedicNames: bảng tra cứu tên VN/Sanskrit, chủ tinh, phẩm vị…
├─ src/VedicAstro.App      # WPF, MVVM (CommunityToolkit.Mvvm) + DI (Microsoft.Extensions.DependencyInjection)
│  ├─ ViewModels/          # MainViewModel, ChartGridViewModel, DashaNodeViewModel…
│  ├─ Controls/            # RasiChartView — lưới lá số Nam Ấn tái sử dụng
│  └─ Themes/              # Dark theme, style toàn bộ control
├─ tests/VedicAstro.Tests  # xUnit: unit + integration với ephemeris thật
└─ ephe/                   # Tệp dữ liệu Swiss Ephemeris (.se1)
```

**Design pattern chính**: MVVM, Dependency Injection, Adapter (`SwissEphemerisService` bọc SwissEphNet), Facade (`ChartCalculator`), Strategy (exporter, yoga rule, varga mapping), Aggregate model (`ChartDocument`).

## Build & chạy

Yêu cầu: Windows 10/11, .NET SDK 10, Visual Studio 2026 (hoặc chỉ CLI).

```bash
dotnet build
dotnet test
dotnet run --project src/VedicAstro.App
```

Chế độ tự kiểm tra UI (mở app, lập lá số mẫu, chụp ảnh từng tab rồi thoát):

```bash
dotnet run --project src/VedicAstro.App -- --smoke <thư-mục-output>
```

## Quy trình dùng với Fable 5

1. Nhập thông tin sinh → **Lập Lá Số**.
2. Bấm **🤖 Sao chép cho Fable 5** (hoặc **Xuất Markdown**).
3. Dán vào Claude (Fable 5) — file đã kèm sẵn mục *"Yêu cầu luận giải"* hướng dẫn AI phân tích tính cách, sự nghiệp, tài chính, hôn nhân, sức khỏe, dasha… bằng tiếng Việt, bám sát dữ liệu đã tính.

## Mở rộng

- **Thêm yoga mới**: tạo class implement `IYogaRule` trong `Core/Services/Yogas`, đăng ký thêm một dòng trong `App.xaml.cs`.
- **Thêm định dạng xuất**: implement `IChartExporter`.
- **Thêm hệ dasha khác** (Ashtottari, Yogini…): implement `IDashaCalculator`.
- **Đổi backend thiên văn**: implement `IEphemerisService`.
- Ý tưởng tiếp theo: lá số Bắc Ấn, transit/gochara, Shadbala, Ashtakavarga, in PDF.

## Ghi chú chuyên môn

- Hoàng đạo nirayana, hệ nhà **Whole Sign**, năm dasha **365.25 ngày** (quy ước phổ biến của JHora/Parashara's Light).
- Vara đổi ngày tại **mặt trời mọc** (sinh trước bình minh tính vara hôm trước).
- Với ngày sinh trước 1975 ở Việt Nam, múi giờ từng thay đổi (+7/+8/+9 theo thời kỳ) — hãy kiểm tra và chỉnh ô **UTC +** cho đúng thời điểm lịch sử.
