using System.Globalization;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using SecureTunnelManager.Core.Services;
using SecureTunnelManager.UI.Services;

namespace SecureTunnelManager.UI.ViewModels;

public partial class JumpHostPasswordUrgentBannerViewModel : ObservableObject
{
    private readonly IJumpHostService _jumpHostService;
    private readonly IJumpHostPasswordExpiryService _passwordExpiryService;
    private readonly ILocalizationService _localization;
    private readonly SemaphoreSlim _refreshGate = new(1, 1);

    public JumpHostPasswordUrgentBannerViewModel(
        IJumpHostService jumpHostService,
        IJumpHostPasswordExpiryService passwordExpiryService,
        ILocalizationService localization)
    {
        _jumpHostService = jumpHostService;
        _passwordExpiryService = passwordExpiryService;
        _localization = localization;

        _localization.LanguageChanged += (_, _) => _ = RefreshAsync();
        _passwordExpiryService.PasswordExpiresAtUpdated += (_, _) => _ = RefreshAsync();
    }

    [ObservableProperty]
    private bool _isVisible;

    [ObservableProperty]
    private string _message = string.Empty;

    public async Task RefreshAsync(CancellationToken cancellationToken = default)
    {
        if (!await _refreshGate.WaitAsync(0, cancellationToken).ConfigureAwait(false))
            return;

        try
        {
            var jumpHosts = await _jumpHostService.GetAllAsync(cancellationToken).ConfigureAwait(false);
            var urgent = jumpHosts
                .Where(_passwordExpiryService.IsExpiringUrgently)
                .OrderBy(h => h.PasswordExpiresAt)
                .ToList();

            var dispatcher = System.Windows.Application.Current?.Dispatcher;
            if (dispatcher is null || dispatcher.CheckAccess())
            {
                ApplyState(urgent);
                return;
            }

            await dispatcher.InvokeAsync(() => ApplyState(urgent), DispatcherPriority.Background);
        }
        finally
        {
            _refreshGate.Release();
        }
    }

    private void ApplyState(IReadOnlyList<Core.Models.JumpHost> urgent)
    {
        if (urgent.Count == 0)
        {
            IsVisible = false;
            Message = string.Empty;
            return;
        }

        IsVisible = true;

        if (urgent.Count == 1)
        {
            var host = urgent[0];
            var expiresText = host.PasswordExpiresAt!.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            Message = _localization.Format("Banner.JumpHostPasswordUrgentSingle", host.Name, expiresText);
            return;
        }

        Message = _localization.Format("Banner.JumpHostPasswordUrgentMultiple", urgent.Count);
    }
}