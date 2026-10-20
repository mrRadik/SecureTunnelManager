using System.Windows.Controls;
using System.Windows.Input;
using SecureTunnelManager.UI.Helpers;

namespace SecureTunnelManager.UI.Views.Controls;

public partial class RdpView
{
    public RdpView() => InitializeComponent();

    private void OnTagFilterScrollWheel(object sender, MouseWheelEventArgs e)
    {
        if (sender is ScrollViewer viewer)
            ScrollViewerHorizontalWheel.Apply(viewer, e);
    }
}
