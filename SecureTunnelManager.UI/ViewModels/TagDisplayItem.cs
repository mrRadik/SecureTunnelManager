using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;

namespace SecureTunnelManager.UI.ViewModels;

public sealed class TagDisplayItem
{
    public required string Name { get; init; }
    public required System.Windows.Media.Brush Background { get; init; }
    public required System.Windows.Media.Brush Foreground { get; init; }
}

public partial class TagFilterItemViewModel : ObservableObject
{
    public required string Name { get; init; }
    public required System.Windows.Media.Brush Background { get; init; }
    public required System.Windows.Media.Brush Foreground { get; init; }

    [ObservableProperty] private bool _isSelected;
}
