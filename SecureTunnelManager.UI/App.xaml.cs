using System.IO;
using System.Windows;
using System.Windows.Threading;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SecureTunnelManager.Core;
using SecureTunnelManager.Core.Services;
using SecureTunnelManager.Data;
using SecureTunnelManager.Infrastructure;
using SecureTunnelManager.Infrastructure.Logging;
using SecureTunnelManager.Infrastructure.Services;
using SecureTunnelManager.UI.Services;
using SecureTunnelManager.UI.ViewModels;
using Serilog;

namespace SecureTunnelManager.UI;

public partial class App : System.Windows.Application
{
    private IHost? _host;
    private TrayIconService? _tray;
    private SingleInstanceManager? _singleInstance;
    private bool _isExiting;

    public static IServiceProvider Services =>
        ((App)Current)._host?.Services
        ?? throw new InvalidOperationException("Application host is not initialized.");

    protected override async void OnStartup(StartupEventArgs e)
    {
        var appData = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SecureTunnelManager");
        Directory.CreateDirectory(appData);
        var dbPath = Path.Combine(appData, "secure-tunnel-manager.db");
        var logDir = Path.Combine(appData, "logs");
        SerilogConfiguration.ConfigureSerilog(logDir);
        AttachCrashLogging();

        _singleInstance = new SingleInstanceManager();
        if (!_singleInstance.IsFirstInstance)
        {
            _singleInstance.RequestActivation();
            _singleInstance.Dispose();
            _singleInstance = null;
            Shutdown();
            return;
        }

        base.OnStartup(e);

#if DEBUG
        System.Diagnostics.Debug.Assert(ResourceTagPalette.SelfCheck());
#endif

        _host = Host.CreateDefaultBuilder()
            .UseContentRoot(AppContext.BaseDirectory)
            .ConfigureServices(services =>
            {
                services.AddSecureTunnelInfrastructure(dbPath, logDir);
                services.AddSingleton<ILocalizationService, LocalizationService>();
                services.AddSingleton<IThemeService, ThemeService>();
                services.AddSingleton<IDialogService, DialogService>();
                services.AddSingleton<INotificationService, NotificationService>();
                services.AddSingleton<NotificationCenterViewModel>();
                services.AddSingleton<UpdatePromptService>();
                services.AddSingleton<WhatsNewService>();
                services.AddSingleton<TrayIconService>();
                services.AddSingleton<JumpHostPasswordExpiryNotifier>();
                services.AddSingleton<JumpHostPasswordUrgentBannerViewModel>();
                services.AddHostedService<Hosting.UpdateCheckHostedService>();
                services.AddHostedService<Hosting.JumpHostPasswordExpiryNotificationHostedService>();
                services.AddSingleton<MainViewModel>();
                services.AddSingleton<SettingsViewModel>();
                services.AddSingleton<RdpViewModel>();
                services.AddSingleton<ShareViewModel>();
                services.AddSingleton<JumpHostsViewModel>();
                services.AddTransient<VaultSetupViewModel>();
                services.AddTransient<UnlockVaultViewModel>();
                services.AddTransient<TunnelEditorViewModel>();
                services.AddTransient<RdpEditorViewModel>();
                services.AddTransient<JumpHostEditorViewModel>();
            })
            .Build();

        await _host.StartAsync().ConfigureAwait(true);
        await DatabaseInitializer.InitializeAsync(_host.Services).ConfigureAwait(true);
        await InlineJumpHostMigration.MigrateAsync(_host.Services).ConfigureAwait(true);
        await JumpHostConsolidationMigration.MigrateAsync(_host.Services).ConfigureAwait(true);
        await Services.GetRequiredService<ICredentialService>()
            .DeleteUnreferencedAsync()
            .ConfigureAwait(true);

        var settingsService = Services.GetRequiredService<ISettingsService>();
        var localization = Services.GetRequiredService<ILocalizationService>();
        var themeService = Services.GetRequiredService<IThemeService>();
        var appSettings = await settingsService.GetSettingsAsync().ConfigureAwait(true);
        localization.ApplyLanguage(appSettings.UiLanguage);
        themeService.ApplyTheme(appSettings.UiTheme);
        Resources["Loc"] = localization;

        // Create main window early so modal dialogs can use it as Owner after first show.
        var main = new MainWindow
        {
            DataContext = Services.GetRequiredService<MainViewModel>(),
            WindowStartupLocation = WindowStartupLocation.CenterScreen
        };
        MainWindow = main;

        var vault = Services.GetRequiredService<IVaultService>();
        var dialog = Services.GetRequiredService<IDialogService>();

        if (!await vault.IsVaultInitializedAsync().ConfigureAwait(true))
        {
            if (!await dialog.ShowVaultSetupAsync().ConfigureAwait(true))
            {
                ShutdownApplication();
                return;
            }
        }
        else if (!await dialog.ShowUnlockVaultAsync().ConfigureAwait(true))
        {
            // Allow tray-only mode; user can unlock later
        }

        _tray = Services.GetRequiredService<TrayIconService>();
        _tray.OpenRequested += (_, _) => ShowMainWindow();
        _tray.ExitRequested += (_, _) => ShutdownApplication();

        main.Show();

        if (MainWindow.DataContext is MainViewModel vm)
            await vm.LoadCommand.ExecuteAsync(null).ConfigureAwait(true);

        if (Services.GetService<JumpHostPasswordUrgentBannerViewModel>() is { } urgentBanner)
            await urgentBanner.RefreshAsync().ConfigureAwait(true);

        _singleInstance.StartActivationListener(ShowMainWindow);

        var whatsNew = Services.GetRequiredService<WhatsNewService>();
        await whatsNew.TryShowWhatsNewAsync().ConfigureAwait(true);

        if (appSettings.CheckForUpdatesOnStartup)
            _ = CheckForUpdatesOnStartupAsync();
    }

    private void AttachCrashLogging()
    {
        DispatcherUnhandledException += OnDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception ex)
                Log.Fatal(ex, "Unhandled domain exception");
            else
                Log.Fatal("Unhandled domain exception: {Object}", args.ExceptionObject);
            Log.CloseAndFlush();
        };
        TaskScheduler.UnobservedTaskException += (_, args) =>
        {
            Log.Fatal(args.Exception, "Unobserved task exception");
            args.SetObserved();
        };
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs args)
    {
        Log.Fatal(args.Exception, "Unhandled dispatcher exception");
        Log.CloseAndFlush();
        args.Handled = true;
        try
        {
            System.Windows.MessageBox.Show(
                args.Exception.Message,
                "Secure Tunnel Manager",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
        catch
        {
            // ponytail: last-chance UI; if MessageBox itself fails we still shut down
        }

        ShutdownApplication();
    }

    private async Task CheckForUpdatesOnStartupAsync()
    {
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(3)).ConfigureAwait(true);
            var updatePrompt = Services.GetRequiredService<UpdatePromptService>();
            await updatePrompt.CheckAndPromptAsync(silentWhenUpToDate: true).ConfigureAwait(true);
        }
        catch
        {
            // Startup update check must not block or crash the app.
        }
    }

    public void ShowMainWindow()
    {
        if (MainWindow is null) return;
        MainWindow.Show();
        MainWindow.WindowState = WindowState.Normal;
        MainWindow.Activate();
    }

    public void ShutdownApplication()
    {
        if (_isExiting) return;
        _isExiting = true;
        Shutdown();
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        try
        {
            if (_host?.Services.GetService(typeof(ITunnelManagerService)) is ITunnelManagerService tunnelManager)
                await tunnelManager.StopAllAsync().ConfigureAwait(false);
        }
        catch
        {
            // ignore shutdown errors
        }

        _tray?.Dispose();
        if (_host?.Services.GetService(typeof(IThemeService)) is IDisposable themeService)
            themeService.Dispose();
        _singleInstance?.Dispose();
        _singleInstance = null;

        if (_host is not null)
        {
            await _host.StopAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(false);
            _host.Dispose();
        }

        Log.CloseAndFlush();
        base.OnExit(e);
    }
}
