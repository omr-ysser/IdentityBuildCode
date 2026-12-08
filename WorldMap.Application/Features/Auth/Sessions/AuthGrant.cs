using System;
using System.Collections.Generic;
using System.Text;

using WorldMap.Application.Features.Auth.Login;

namespace WorldMap.Application.Features.Auth.Sessions;

public sealed record AuthGrant(
    LoginResponse Response,
    string RefreshToken,
    DateTimeOffset SessionExpiresAtUtc);
