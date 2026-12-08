using System;

namespace WorldMap.Domain.Entities.Common;

public abstract class AuditableEntity
{
    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedByAccountId { get; set; }

    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedByAccountId { get; set; }
}