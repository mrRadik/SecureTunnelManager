using System.Windows.Media;
using SecureTunnelManager.Core;
using SecureTunnelManager.Core.Models;
using SecureTunnelManager.UI.ViewModels;

namespace SecureTunnelManager.UI.Helpers;

internal static class TagBrushFactory
{
    public static TagDisplayItem CreateDisplayItem(ResourceTag tag, int? avoidPaletteIndex = null)
    {
        var brushes = CreateBrushes(tag, avoidPaletteIndex);
        return new TagDisplayItem
        {
            Name = tag.Name.Trim(),
            Background = brushes.Background,
            Foreground = brushes.Foreground
        };
    }

    public static IReadOnlyList<TagDisplayItem> CreateDisplayItems(IReadOnlyList<ResourceTag> tags)
    {
        var list = new List<TagDisplayItem>();
        int? previousPaletteIndex = null;

        foreach (var tag in tags)
        {
            if (string.IsNullOrWhiteSpace(tag.Name))
                continue;

            list.Add(CreateDisplayItem(tag, previousPaletteIndex));
            var resolved = ResourceTagPalette.ResolvePaletteIndex(tag, previousPaletteIndex);
            if (resolved >= 0)
                previousPaletteIndex = resolved;
        }

        return list;
    }

    public static TagDisplayBrushes CreateBrushes(ResourceTag tag, int? avoidPaletteIndex = null)
    {
        var (bg, fg) = ResourceTagPalette.GetColors(tag, avoidPaletteIndex);
        return new TagDisplayBrushes(BrushFromHex(bg), BrushFromHex(fg));
    }

    public static System.Windows.Media.Brush BrushFromHex(string hex)
    {
        var brush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(hex));
        brush.Freeze();
        return brush;
    }
}

internal readonly record struct TagDisplayBrushes(System.Windows.Media.Brush Background, System.Windows.Media.Brush Foreground);
