using System;
using System.Collections.Generic;
using System.Text;

namespace WorldMap.Domain.Entities;

public sealed class RefreshToken
{
    public required string Digest { get; set; }
    public Guid SessionId { get; set; }

    public DateTimeOffset? UsedAtUtc { get; set; }
}
