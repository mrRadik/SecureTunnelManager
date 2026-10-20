using System.Windows.Controls;
using System.Windows.Input;

namespace SecureTunnelManager.UI.Helpers;

internal static class ScrollViewerHorizontalWheel
{
    public static void Apply(ScrollViewer viewer, MouseWheelEventArgs e)
    {
        if (viewer.ScrollableWidth <= 0)
            return;

        e.Handled = true;
        var offset = viewer.HorizontalOffset - e.Delta;
        if (offset < 0)
            offset = 0;
        else if (offset > viewer.ScrollableWidth)
            offset = viewer.ScrollableWidth;

        viewer.ScrollToHorizontalOffset(offset);
    }
}
