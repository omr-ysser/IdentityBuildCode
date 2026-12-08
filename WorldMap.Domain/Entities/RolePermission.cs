using System;
using WorldMap.Domain.Entities.Common;

namespace WorldMap.Domain.Entities;

public sealed class RolePermission : AuditableEntity
{
    public Guid RoleId { get; set; }
    public Guid PermissionId { get; set; }

    public DateTimeOffset? DeletedAtUtc { get; set; }
    public Guid? DeletedByAccountId { get; set; }
}