using Microsoft.UI.Xaml.Controls;
using Takt.Wpf.ViewModels;

namespace Takt.Wpf.Views;

public sealed partial class TaktFtpServerView : UserControl
{
    public TaktEcnDownloadViewModel ViewModel { get; private set; } = null!;

    public TaktFtpServerView()
    {
        InitializeComponent();
    }

    public void Attach(TaktEcnDownloadViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = viewModel;
    }
}
