namespace SecureTunnelManager.Core.Models;

/// <summary>User-defined label on an RDP computer (and potentially other resources).</summary>
public class ResourceTag
{
    public string Name { get; set; } = string.Empty;

    /// <summary>Optional #RRGGBB background; when empty, a stable palette color is used.</summary>
    public string? Color { get; set; }
}
