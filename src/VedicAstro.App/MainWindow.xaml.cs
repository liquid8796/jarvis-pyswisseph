using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace VedicAstro.App;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        SourceInitialized += (_, _) => TryEnableDarkTitleBar();
    }

    /// <summary>Asks DWM for a dark title bar on Windows 10 1809+ / Windows 11; harmless elsewhere.</summary>
    private void TryEnableDarkTitleBar()
    {
        try
        {
            var handle = new WindowInteropHelper(this).Handle;
            var enabled = 1;
            _ = DwmSetWindowAttribute(handle, 20 /* DWMWA_USE_IMMERSIVE_DARK_MODE */, ref enabled, sizeof(int));
        }
        catch
        {
            // cosmetic only — ignore on unsupported systems
        }
    }

    [DllImport("dwmapi.dll", PreserveSig = true)]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);
}
