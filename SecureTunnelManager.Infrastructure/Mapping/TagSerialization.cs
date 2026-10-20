using System.Text.Json;
using SecureTunnelManager.Core.Models;

namespace SecureTunnelManager.Infrastructure.Mapping;

internal static class TagSerialization
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    public static string? Serialize(IReadOnlyList<ResourceTag> tags) =>
        tags.Count == 0 ? null : JsonSerializer.Serialize(tags, Options);

    public static List<ResourceTag> Deserialize(string? json) =>
        string.IsNullOrWhiteSpace(json)
            ? new List<ResourceTag>()
            : JsonSerializer.Deserialize<List<ResourceTag>>(json, Options) ?? new List<ResourceTag>();
}
