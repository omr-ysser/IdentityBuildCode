using System;
using WorldMap.Domain.Entities.Common;

namespace WorldMap.Domain.Entities;

public sealed class Account : AuditableEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public string? FullName { get; set; }

    public required string Email { get; set; }
    public required string NormalizedEmail { get; set; }
    public required string PasswordHash { get; set; }

    public bool Enabled { get; set; } = true;
    public bool Verified { get; set; }

    public Guid SecurityVersion { get; set; } = Guid.NewGuid();

    public DateTimeOffset? DeletedAtUtc { get; set; }
    public Guid? DeletedByAccountId { get; set; }
}