using System;
using System.Collections.Generic;
using System.Text;

namespace WorldMap.Application.Features.Auth.Login;

public sealed record LoginResponse(
    Guid AccountId,
    string Email,
    bool Verified,
    string[] Roles,
    string[] Permissions,
    string TokenType,
    string AccessToken,
    DateTimeOffset ExpiresAtUtc);
