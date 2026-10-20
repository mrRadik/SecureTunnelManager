using SecureTunnelManager.Core.Models;

namespace SecureTunnelManager.Core;

public static class ResourceTagPalette
{
    private static readonly (string Background, string Foreground)[] Palette =
    [
        ("#264653", "#E9F5F2"),
        ("#2A6F97", "#E8F4FC"),
        ("#1D5C63", "#E0F4F5"),
        ("#0E7490", "#E0F7FA"),
        ("#4338CA", "#EEEEFF"),
        ("#4A5899", "#EEF0FF"),
        ("#5C4B8A", "#F0EBFF"),
        ("#6B4E9B", "#F3EDFF"),
        ("#7B3F8E", "#F9EEFC"),
        ("#9B4E6B", "#FFEEF5"),
        ("#BE123C", "#FFE4E9"),
        ("#9A3412", "#FFEDE8"),
        ("#B45309", "#FFF4E6"),
        ("#8B6914", "#FFF8E6"),
        ("#4E7C59", "#EAF6ED"),
        ("#2D6A4F", "#E8F5EE"),
        ("#047857", "#D1FAE5"),
        ("#4D7C0F", "#ECFCCB"),
        ("#3D6E5A", "#E6F5EF"),
        ("#A21CAF", "#FAE8FF"),
        ("#B91C1C", "#FEE2E2"),
        ("#7C2D12", "#FDE8E4"),
        ("#155E75", "#CFFAFE"),
        ("#1E40AF", "#DBEAFE")
    ];

    public static (string BackgroundHex, string ForegroundHex) GetColors(ResourceTag tag, int? avoidPaletteIndex = null)
    {
        if (TryParseHex(tag.Color, out var custom))
            return (custom, GetContrastingForeground(custom));

        var index = ResolvePaletteIndex(tag, avoidPaletteIndex);
        return Palette[index];
    }

    /// <summary>Stable palette slot for a tag name (before adjacent de-duplication).</summary>
    public static int GetPaletteIndex(string name) =>
        (int)(HashTagName(NormalizeName(name)) % (uint)Palette.Length);

    /// <summary>Palette slot used for display; passes <paramref name="avoidPaletteIndex"/> to keep neighbors distinct.</summary>
    public static int ResolvePaletteIndex(ResourceTag tag, int? avoidPaletteIndex = null)
    {
        if (TryParseHex(tag.Color, out _))
            return -1;

        var index = GetPaletteIndex(tag.Name);
        if (avoidPaletteIndex is int avoid && avoid >= 0 && index == avoid)
            index = PickAlternateIndex(tag.Name, avoid);

        return index;
    }

    public static List<ResourceTag> ParseInput(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return [];

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var list = new List<ResourceTag>();
        foreach (var part in text.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            var name = part.Trim();
            if (name.Length == 0 || !seen.Add(name))
                continue;

            list.Add(new ResourceTag { Name = name });
        }

        return list;
    }

    public static string FormatInput(IReadOnlyList<ResourceTag> tags) =>
        string.Join(", ", tags.Select(t => t.Name.Trim()).Where(n => n.Length > 0));

    private static string NormalizeName(string name) => name.Trim();

    private static uint HashTagName(string name)
    {
        var hash = 2166136261u;
        foreach (var c in name.ToLowerInvariant())
        {
            hash ^= c;
            hash *= 16777619u;
        }

        return hash;
    }

    private static int PickAlternateIndex(string name, int avoid)
    {
        if (Palette.Length <= 1)
            return avoid;

        var start = (int)((HashTagName(name) >> 16) % (uint)Palette.Length);
        for (var i = 0; i < Palette.Length; i++)
        {
            var candidate = (start + i) % Palette.Length;
            if (candidate != avoid)
                return candidate;
        }

        return (avoid + 1) % Palette.Length;
    }

    private static bool TryParseHex(string? value, out string hex)
    {
        hex = string.Empty;
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var trimmed = value.Trim();
        if (!trimmed.StartsWith('#'))
            trimmed = "#" + trimmed;

        if (trimmed.Length != 7 && trimmed.Length != 9)
            return false;

        for (var i = 1; i < trimmed.Length; i++)
        {
            if (!IsHexChar(trimmed[i]))
                return false;
        }

        hex = trimmed.Length == 7 ? trimmed : trimmed[..7];
        return true;
    }

    private static string GetContrastingForeground(string backgroundHex)
    {
        var hex = backgroundHex.TrimStart('#');
        if (hex.Length < 6)
            return "#FFFFFF";

        var r = ParseHexByte(hex, 0);
        var g = ParseHexByte(hex, 2);
        var b = ParseHexByte(hex, 4);
        var luminance = (0.299 * r + 0.587 * g + 0.114 * b) / 255;
        return luminance > 0.62 ? "#1C1E24" : "#FFFFFF";
    }

    private static bool IsHexChar(char c) =>
        c is >= '0' and <= '9'
            or >= 'a' and <= 'f'
            or >= 'A' and <= 'F';

    private static int ParseHexByte(string hex, int start) =>
        int.Parse(hex.AsSpan(start, 2), System.Globalization.NumberStyles.HexNumber);

    public static bool SelfCheck()
    {
        var colors = GetColors(new ResourceTag { Name = "prod" });
        if (string.IsNullOrEmpty(colors.BackgroundHex) || string.IsNullOrEmpty(colors.ForegroundHex))
            return false;

        var parsed = ParseInput("a, b, a");
        if (parsed.Count != 2
            || !string.Equals(parsed[0].Name, "a", StringComparison.Ordinal)
            || !string.Equals(parsed[1].Name, "b", StringComparison.Ordinal))
            return false;

        if (Palette.Length < 16)
            return false;

        var tag = new ResourceTag { Name = "collision-test" };
        var baseIndex = GetPaletteIndex(tag.Name);
        var resolved = ResolvePaletteIndex(tag, baseIndex);
        return resolved != baseIndex;
    }
}
