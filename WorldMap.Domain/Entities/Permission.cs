using System;

namespace WorldMap.Domain.Entities;

public sealed class Permission
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public required string Key { get; set; }
    public required string Name { get; set; }
    public required string NormalizedName { get; set; }

    public DateTimeOffset? DeletedAtUtc { get; set; }
    public Guid? DeletedByAccountId { get; set; }
}