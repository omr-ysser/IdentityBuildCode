using System;
using WorldMap.Domain.Entities.Common;

namespace WorldMap.Domain.Entities;

public sealed class Role : AuditableEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public required string Key { get; set; }
    public required string Name { get; set; }
    public required string NormalizedName { get; set; }
    public bool PermissionsCustomized { get; set; }

    public DateTimeOffset? DeletedAtUtc { get; set; }
    public Guid? DeletedByAccountId { get; set; }
}