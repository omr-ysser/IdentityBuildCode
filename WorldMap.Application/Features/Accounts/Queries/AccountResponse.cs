using System;
using System.Collections.Generic;
using System.Text;

using System.Text.Json.Serialization;

namespace WorldMap.Application.Features.Accounts.Queries;

public sealed record AccountResponse(
    Guid Id,
    string Email,
    bool Enabled,
    bool Verified,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? UpdatedAtUtc,

    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    string[]? Roles,

    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    string[]? Permissions);