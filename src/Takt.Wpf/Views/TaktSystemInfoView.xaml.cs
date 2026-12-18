using Microsoft.UI.Xaml.Controls;
using Takt.Wpf.ViewModels;

namespace Takt.Wpf.Views;

public sealed partial class TaktSystemInfoView : UserControl
{
    public TaktEcnDownloadViewModel ViewModel { get; private set; } = null!;

    public TaktSystemInfoView()
    {
        InitializeComponent();
    }

    public void Attach(TaktEcnDownloadViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = viewModel;
    }
}
