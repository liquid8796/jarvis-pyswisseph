using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Extensions.DependencyInjection;
using VedicAstro.App.Services;
using VedicAstro.App.ViewModels;
using VedicAstro.Core.Abstractions;
using VedicAstro.Core.Export;
using VedicAstro.Core.Services;
using VedicAstro.Core.Services.Yogas;

namespace VedicAstro.App;

public partial class App : Application
{
    private ServiceProvider? _services;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _services = BuildServices();
        var window = new MainWindow
        {
            DataContext = _services.GetRequiredService<MainViewModel>(),
        };
        MainWindow = window;
        window.Show();

        if (e.Args.Contains("--smoke"))
            _ = RunSmokeAsync(window, e.Args);
    }

    private static ServiceProvider BuildServices()
    {
        var services = new ServiceCollection();

        services.AddSingleton<IEphemerisService>(_ =>
            new SwissEphemerisService(Path.Combine(AppContext.BaseDirectory, "ephe")));
        services.AddSingleton<IVargaCalculator, VargaCalculator>();
        services.AddSingleton<IDashaCalculator, VimshottariDashaCalculator>();
        services.AddSingleton<IPanchangaCalculator, PanchangaCalculator>();

        // Yoga rules are an open extension point: add a rule class, register it here.
        services.AddSingleton<IYogaRule, GajakesariYogaRule>();
        services.AddSingleton<IYogaRule, BudhadityaYogaRule>();
        services.AddSingleton<IYogaRule, ChandraMangalaYogaRule>();
        services.AddSingleton<IYogaRule, PanchaMahapurushaYogaRule>();
        services.AddSingleton<IYogaRule, KemadrumaYogaRule>();

        services.AddSingleton<IChartCalculator, ChartCalculator>();
        services.AddSingleton<MarkdownChartExporter>();
        services.AddSingleton<JsonChartExporter>();
        services.AddSingleton<IFileSaveService, FileSaveService>();
        services.AddSingleton<MainViewModel>();

        return services.BuildServiceProvider();
    }

    /// <summary>
    /// Headless verification mode (<c>--smoke [outputDir]</c>): computes a sample chart,
    /// saves a window screenshot + status file, then exits. Used by CI/dev checks.
    /// </summary>
    private static async Task RunSmokeAsync(MainWindow window, string[] args)
    {
        var outDir = args.SkipWhile(a => a != "--smoke").Skip(1).FirstOrDefault()
                     ?? AppContext.BaseDirectory;
        Directory.CreateDirectory(outDir);

        try
        {
            // Let the window finish its first render.
            await Task.Delay(600);

            var vm = (MainViewModel)window.DataContext;
            vm.LoadSampleData();
            await vm.ComputeCommand.ExecuteAsync(null);
            await Task.Delay(600); // allow result panel + charts to render

            async Task CaptureAsync(string name)
            {
                await Task.Delay(350); // let the current content render
                var bitmap = new RenderTargetBitmap(
                    (int)window.ActualWidth, (int)window.ActualHeight, 96, 96, PixelFormats.Pbgra32);
                bitmap.Render(window);
                var encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(bitmap));
                using var stream = File.Create(Path.Combine(outDir, name));
                encoder.Save(stream);
            }

            for (var tab = 0; tab < window.ResultTabs.Items.Count; tab++)
            {
                window.ResultTabs.SelectedIndex = tab;
                await CaptureAsync($"smoke-tab{tab}.png");
            }

            // Verify the English localization end-to-end as well.
            vm.SwitchLanguage(Core.Domain.AppLanguage.En);
            window.ResultTabs.SelectedIndex = 0;
            await CaptureAsync("smoke-en.png");
            vm.SwitchLanguage(Core.Domain.AppLanguage.Vi);

            File.WriteAllText(Path.Combine(outDir, "smoke-status.txt"),
                $"HasResult={vm.HasResult}\nStatus={vm.StatusMessage}\n");
        }
        catch (Exception ex)
        {
            File.WriteAllText(Path.Combine(outDir, "smoke-error.txt"), ex.ToString());
        }
        finally
        {
            window.Dispatcher.Invoke(() => Current.Shutdown());
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _services?.Dispose();
        base.OnExit(e);
    }
}
