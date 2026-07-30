using System.Windows.Controls;

namespace VedicAstro.App.Controls;

/// <summary>South-Indian style chart grid; DataContext must be a <see cref="ViewModels.ChartGridViewModel"/>.</summary>
public partial class RasiChartView : UserControl
{
    public RasiChartView() => InitializeComponent();
}
