using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SecureTunnelManager.UI.Helpers;

namespace SecureTunnelManager.UI.Views.Controls;

public partial class ResourceTagStrip : System.Windows.Controls.UserControl
{
    public static readonly DependencyProperty TagsProperty =
        DependencyProperty.Register(nameof(Tags), typeof(IEnumerable), typeof(ResourceTagStrip), new PropertyMetadata(null));

    public ResourceTagStrip() => InitializeComponent();

    public IEnumerable? Tags
    {
        get => (IEnumerable?)GetValue(TagsProperty);
        set => SetValue(TagsProperty, value);
    }

    private void OnTagScrollWheel(object sender, MouseWheelEventArgs e)
    {
        if (sender is ScrollViewer viewer)
            ScrollViewerHorizontalWheel.Apply(viewer, e);
    }
}
