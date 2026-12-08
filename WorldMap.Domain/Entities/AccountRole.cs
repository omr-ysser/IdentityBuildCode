using WorldMap.Domain.Entities.Common;

namespace WorldMap.Domain.Entities;

public sealed class AccountRole : AuditableEntity
{
    public Guid AccountId { get; init; }

    public Guid RoleId { get; init; }

    public DateTimeOffset? DeletedAtUtc { get; set; }

    public Guid? DeletedByAccountId { get; set; }
}