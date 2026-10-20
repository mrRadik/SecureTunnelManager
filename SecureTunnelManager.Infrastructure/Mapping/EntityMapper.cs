using SecureTunnelManager.Core.Models;
using SecureTunnelManager.Data.Entities;

namespace SecureTunnelManager.Infrastructure.Mapping;

internal static class EntityMapper
{
    public static JumpHost ToModel(JumpHostEntity entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        Host = entity.Host,
        Port = entity.Port,
        Username = entity.Username,
        AuthMethod = (AuthMethod)entity.AuthMethod,
        CredentialId = entity.CredentialId,
        PrivateKeyPath = entity.PrivateKeyPath,
        KeyPassphraseCredentialId = entity.KeyPassphraseCredentialId,
        PasswordExpiresAt = entity.PasswordExpiresAt,
        CreatedDate = entity.CreatedDate,
        ModifiedDate = entity.ModifiedDate
    };

    public static JumpHostEntity ToEntity(JumpHost jumpHost) => new()
    {
        Id = jumpHost.Id,
        Name = jumpHost.Name,
        Host = jumpHost.Host,
        Port = jumpHost.Port,
        Username = jumpHost.Username,
        AuthMethod = (int)jumpHost.AuthMethod,
        CredentialId = jumpHost.CredentialId,
        PrivateKeyPath = jumpHost.PrivateKeyPath,
        KeyPassphraseCredentialId = jumpHost.KeyPassphraseCredentialId,
        PasswordExpiresAt = jumpHost.PasswordExpiresAt,
        CreatedDate = jumpHost.CreatedDate,
        ModifiedDate = jumpHost.ModifiedDate
    };

    public static void UpdateEntity(JumpHostEntity entity, JumpHost jumpHost)
    {
        entity.Name = jumpHost.Name;
        entity.Host = jumpHost.Host;
        entity.Port = jumpHost.Port;
        entity.Username = jumpHost.Username;
        entity.AuthMethod = (int)jumpHost.AuthMethod;
        entity.CredentialId = jumpHost.CredentialId;
        entity.PrivateKeyPath = jumpHost.PrivateKeyPath;
        entity.KeyPassphraseCredentialId = jumpHost.KeyPassphraseCredentialId;
        entity.PasswordExpiresAt = jumpHost.PasswordExpiresAt;
    }

    public static Credential ToModel(CredentialEntity entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        Username = entity.Username,
        CreatedDate = entity.CreatedDate
    };

    public static RdpTarget ToModel(RdpTargetEntity entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        Description = entity.Description,
        IconKey = entity.IconKey,
        GroupName = entity.GroupName,
        Tags = TagSerialization.Deserialize(entity.TagsJson),
        JumpHosts = JumpHostSerialization.Deserialize(entity.JumpHostsJson),
        RdpHost = entity.RdpHost,
        RdpPort = entity.RdpPort,
        RdpCredentialId = entity.RdpCredentialId,
        LocalPort = entity.LocalPort,
        LocalBindAddress = string.IsNullOrWhiteSpace(entity.LocalBindAddress) ? "127.0.0.1" : entity.LocalBindAddress,
        CreatedDate = entity.CreatedDate,
        ModifiedDate = entity.ModifiedDate
    };

    public static RdpTargetEntity ToEntity(RdpTarget target) => new()
    {
        Id = target.Id,
        Name = target.Name,
        Description = target.Description,
        IconKey = target.IconKey,
        GroupName = target.GroupName,
        TagsJson = TagSerialization.Serialize(target.Tags),
        JumpHostsJson = target.JumpHosts.Count > 0 ? JumpHostSerialization.Serialize(target.JumpHosts) : null,
        RdpHost = target.RdpHost,
        RdpPort = target.RdpPort,
        RdpCredentialId = target.RdpCredentialId,
        LocalPort = target.LocalPort,
        LocalBindAddress = target.LocalBindAddress,
        CreatedDate = target.CreatedDate,
        ModifiedDate = target.ModifiedDate
    };

    public static void UpdateEntity(RdpTargetEntity entity, RdpTarget target)
    {
        entity.Name = target.Name;
        entity.Description = target.Description;
        entity.IconKey = target.IconKey;
        entity.GroupName = target.GroupName;
        entity.TagsJson = TagSerialization.Serialize(target.Tags);
        entity.JumpHostsJson = target.JumpHosts.Count > 0 ? JumpHostSerialization.Serialize(target.JumpHosts) : null;
        entity.RdpHost = target.RdpHost;
        entity.RdpPort = target.RdpPort;
        entity.RdpCredentialId = target.RdpCredentialId;
        entity.LocalPort = target.LocalPort;
        entity.LocalBindAddress = target.LocalBindAddress;
    }

    public static TunnelProfile ToModel(TunnelProfileEntity entity)
    {
        var profile = new TunnelProfile
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            IconKey = entity.IconKey,
            GroupName = entity.GroupName,
            JumpHost = entity.JumpHost,
            JumpPort = entity.JumpPort,
            JumpUsername = entity.JumpUsername,
            JumpAuthMethod = (AuthMethod)entity.JumpAuthMethod,
            JumpCredentialId = entity.JumpCredentialId,
            JumpPrivateKeyPath = entity.JumpPrivateKeyPath,
            JumpKeyPassphraseCredentialId = entity.JumpKeyPassphraseCredentialId,
            TargetHost = entity.TargetHost,
            TargetPort = entity.TargetPort,
            TargetUsername = entity.TargetUsername,
            TargetAuthMethod = (AuthMethod)entity.TargetAuthMethod,
            TargetCredentialId = entity.TargetCredentialId,
            TargetPrivateKeyPath = entity.TargetPrivateKeyPath,
            TargetKeyPassphraseCredentialId = entity.TargetKeyPassphraseCredentialId,
            UseTargetSsh = entity.UseTargetSsh,
            LocalPort = entity.LocalPort,
            LocalBindAddress = string.IsNullOrWhiteSpace(entity.LocalBindAddress) ? "127.0.0.1" : entity.LocalBindAddress,
            RemoteHost = entity.RemoteHost,
            RemotePort = entity.RemotePort,
            StartWithWindows = entity.StartWithWindows,
            CreatedDate = entity.CreatedDate,
            ModifiedDate = entity.ModifiedDate,
            JumpHosts = JumpHostSerialization.Deserialize(entity.JumpHostsJson)
        };

        profile.EnsureJumpHostsFromLegacy();
        return profile;
    }

    public static TunnelProfileEntity ToEntity(TunnelProfile profile)
    {
        profile.SyncLegacyFieldsFromFirstHop();

        return new TunnelProfileEntity
        {
            Id = profile.Id,
            Name = profile.Name,
            Description = profile.Description,
            IconKey = profile.IconKey,
            GroupName = profile.GroupName,
            JumpHost = profile.JumpHost,
            JumpPort = profile.JumpPort,
            JumpUsername = profile.JumpUsername,
            JumpAuthMethod = (int)profile.JumpAuthMethod,
            JumpCredentialId = profile.JumpCredentialId,
            JumpPrivateKeyPath = profile.JumpPrivateKeyPath,
            JumpKeyPassphraseCredentialId = profile.JumpKeyPassphraseCredentialId,
            JumpHostsJson = profile.JumpHosts.Count > 0 ? JumpHostSerialization.Serialize(profile.JumpHosts) : null,
            TargetHost = profile.TargetHost,
            TargetPort = profile.TargetPort,
            TargetUsername = profile.TargetUsername,
            TargetAuthMethod = (int)profile.TargetAuthMethod,
            TargetCredentialId = profile.TargetCredentialId,
            TargetPrivateKeyPath = profile.TargetPrivateKeyPath,
            TargetKeyPassphraseCredentialId = profile.TargetKeyPassphraseCredentialId,
            UseTargetSsh = profile.UseTargetSsh,
            LocalPort = profile.LocalPort,
            LocalBindAddress = profile.LocalBindAddress,
            RemoteHost = profile.RemoteHost,
            RemotePort = profile.RemotePort,
            StartWithWindows = profile.StartWithWindows,
            CreatedDate = profile.CreatedDate,
            ModifiedDate = profile.ModifiedDate
        };
    }

    public static void UpdateEntity(TunnelProfileEntity entity, TunnelProfile profile)
    {
        profile.SyncLegacyFieldsFromFirstHop();

        entity.Name = profile.Name;
        entity.Description = profile.Description;
        entity.IconKey = profile.IconKey;
        entity.GroupName = profile.GroupName;
        entity.JumpHost = profile.JumpHost;
        entity.JumpPort = profile.JumpPort;
        entity.JumpUsername = profile.JumpUsername;
        entity.JumpAuthMethod = (int)profile.JumpAuthMethod;
        entity.JumpCredentialId = profile.JumpCredentialId;
        entity.JumpPrivateKeyPath = profile.JumpPrivateKeyPath;
        entity.JumpKeyPassphraseCredentialId = profile.JumpKeyPassphraseCredentialId;
        entity.JumpHostsJson = profile.JumpHosts.Count > 0 ? JumpHostSerialization.Serialize(profile.JumpHosts) : null;
        entity.TargetHost = profile.TargetHost;
        entity.TargetPort = profile.TargetPort;
        entity.TargetUsername = profile.TargetUsername;
        entity.TargetAuthMethod = (int)profile.TargetAuthMethod;
        entity.TargetCredentialId = profile.TargetCredentialId;
        entity.TargetPrivateKeyPath = profile.TargetPrivateKeyPath;
        entity.TargetKeyPassphraseCredentialId = profile.TargetKeyPassphraseCredentialId;
        entity.UseTargetSsh = profile.UseTargetSsh;
        entity.LocalPort = profile.LocalPort;
        entity.LocalBindAddress = profile.LocalBindAddress;
        entity.RemoteHost = profile.RemoteHost;
        entity.RemotePort = profile.RemotePort;
        entity.StartWithWindows = profile.StartWithWindows;
    }

    public static TunnelExportDto ToExportDto(TunnelProfile profile)
    {
        profile.SyncLegacyFieldsFromFirstHop();

        return new TunnelExportDto
        {
            Name = profile.Name,
            Description = profile.Description,
            IconKey = profile.IconKey,
            GroupName = profile.GroupName,
            JumpHost = profile.JumpHost,
            JumpPort = profile.JumpPort,
            JumpUsername = profile.JumpUsername,
            JumpAuthMethod = profile.JumpAuthMethod,
            JumpPrivateKeyPath = profile.JumpPrivateKeyPath,
            JumpHosts = profile.JumpHosts.Select(h => new JumpHostHopExportDto
            {
                Host = h.Host,
                Port = h.Port,
                Username = h.Username,
                AuthMethod = h.AuthMethod,
                PrivateKeyPath = h.PrivateKeyPath
            }).ToList(),
            TargetHost = profile.TargetHost,
            TargetPort = profile.TargetPort,
            TargetUsername = profile.TargetUsername,
            TargetAuthMethod = profile.TargetAuthMethod,
            TargetPrivateKeyPath = profile.TargetPrivateKeyPath,
            UseTargetSsh = profile.UseTargetSsh,
            LocalPort = profile.LocalPort,
            LocalBindAddress = profile.LocalBindAddress,
            RemoteHost = profile.RemoteHost,
            RemotePort = profile.RemotePort,
            StartWithWindows = profile.StartWithWindows
        };
    }

    public static TunnelProfile FromExportDto(TunnelExportDto dto)
    {
        var profile = new TunnelProfile
        {
            Name = dto.Name,
            Description = dto.Description,
            IconKey = dto.IconKey,
            GroupName = dto.GroupName,
            JumpHost = dto.JumpHost,
            JumpPort = dto.JumpPort,
            JumpUsername = dto.JumpUsername,
            JumpAuthMethod = dto.JumpAuthMethod,
            JumpPrivateKeyPath = dto.JumpPrivateKeyPath,
            TargetHost = dto.TargetHost,
            TargetPort = dto.TargetPort,
            TargetUsername = dto.TargetUsername,
            TargetAuthMethod = dto.TargetAuthMethod,
            TargetPrivateKeyPath = dto.TargetPrivateKeyPath,
            UseTargetSsh = dto.UseTargetSsh,
            LocalPort = dto.LocalPort,
            LocalBindAddress = string.IsNullOrWhiteSpace(dto.LocalBindAddress) ? "127.0.0.1" : dto.LocalBindAddress,
            RemoteHost = dto.RemoteHost,
            RemotePort = dto.RemotePort,
            StartWithWindows = dto.StartWithWindows,
            JumpHosts = dto.JumpHosts?.Select(h => new JumpHostHop
            {
                Host = h.Host,
                Port = h.Port,
                Username = h.Username,
                AuthMethod = h.AuthMethod,
                PrivateKeyPath = h.PrivateKeyPath
            }).ToList() ?? new List<JumpHostHop>()
        };

        profile.EnsureJumpHostsFromLegacy();
        return profile;
    }

    public static RdpExportDto ToExportDto(RdpTarget target) => new()
    {
        Name = target.Name,
        Description = target.Description,
        IconKey = target.IconKey,
        GroupName = target.GroupName,
        Tags = target.Tags.Select(t => new ResourceTag { Name = t.Name, Color = t.Color }).ToList(),
        JumpHosts = target.JumpHosts.Select(h => new JumpHostHopExportDto
        {
            Host = h.Host,
            Port = h.Port,
            Username = h.Username,
            AuthMethod = h.AuthMethod,
            PrivateKeyPath = h.PrivateKeyPath
        }).ToList(),
        RdpHost = target.RdpHost,
        RdpPort = target.RdpPort,
        LocalPort = target.LocalPort,
        LocalBindAddress = target.LocalBindAddress
    };

    public static RdpTarget FromExportDto(RdpExportDto dto)
    {
        return new RdpTarget
        {
            Name = dto.Name,
            Description = dto.Description,
            IconKey = dto.IconKey,
            GroupName = dto.GroupName,
            Tags = dto.Tags?.Select(t => new ResourceTag { Name = t.Name, Color = t.Color }).ToList()
                ?? new List<ResourceTag>(),
            RdpHost = dto.RdpHost,
            RdpPort = dto.RdpPort,
            LocalPort = dto.LocalPort,
            LocalBindAddress = string.IsNullOrWhiteSpace(dto.LocalBindAddress) ? "127.0.0.1" : dto.LocalBindAddress,
            JumpHosts = dto.JumpHosts?.Select(h => new JumpHostHop
            {
                Host = h.Host,
                Port = h.Port,
                Username = h.Username,
                AuthMethod = h.AuthMethod,
                PrivateKeyPath = h.PrivateKeyPath
            }).ToList() ?? new List<JumpHostHop>()
        };
    }
}
