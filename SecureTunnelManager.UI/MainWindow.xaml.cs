using Microsoft.Extensions.DependencyInjection;
using SecureTunnelManager.UI.ViewModels;
using SecureTunnelManager.UI.Windows;

namespace SecureTunnelManager.UI;

public partial class MainWindow : StmChromeWindow
{
    public MainWindow()
    {
        InitializeComponent();
        Activated += (_, _) => TryRefreshUrgentPasswordBanner();
    }

    private static void TryRefreshUrgentPasswordBanner()
    {
        if (System.Windows.Application.Current is not App)
            return;

        _ = App.Services.GetService<JumpHostPasswordUrgentBannerViewModel>()?.RefreshAsync();
    }

    protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
    {
        if (DataContext is ViewModels.MainViewModel { Settings.CloseToTray: true })
        {
            e.Cancel = true;
            if (DataContext is ViewModels.MainViewModel { Notifications: var notifications })
                notifications.DismissTransientUi();
            Hide();
            return;
        }

        e.Cancel = false;
        if (System.Windows.Application.Current is App app)
            app.ShutdownApplication();
    }
}
