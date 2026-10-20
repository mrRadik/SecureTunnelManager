using System.Windows;
using System.Windows.Media;

namespace SecureTunnelManager.UI.Views.Controls;

public partial class ResourceTagChip : System.Windows.Controls.UserControl
{
    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(ResourceTagChip), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty TagBackgroundProperty =
        DependencyProperty.Register(nameof(TagBackground), typeof(System.Windows.Media.Brush), typeof(ResourceTagChip), new PropertyMetadata(System.Windows.Media.Brushes.Transparent));

    public static readonly DependencyProperty TagForegroundProperty =
        DependencyProperty.Register(nameof(TagForeground), typeof(System.Windows.Media.Brush), typeof(ResourceTagChip), new PropertyMetadata(System.Windows.Media.Brushes.White));

    public ResourceTagChip() => InitializeComponent();

    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public System.Windows.Media.Brush TagBackground
    {
        get => (System.Windows.Media.Brush)GetValue(TagBackgroundProperty);
        set => SetValue(TagBackgroundProperty, value);
    }

    public System.Windows.Media.Brush TagForeground
    {
        get => (System.Windows.Media.Brush)GetValue(TagForegroundProperty);
        set => SetValue(TagForegroundProperty, value);
    }
}
