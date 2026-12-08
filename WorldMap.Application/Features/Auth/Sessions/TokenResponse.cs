namespace WorldMap.Application.Features.Auth.Sessions;

public sealed record TokenResponse(
    Guid AccountId,
    string Email,
    bool Verified,
    string[] Roles,
    string[] Permissions,
    string TokenType,
    string AccessToken,
    DateTimeOffset ExpiresAtUtc,
    string RefreshToken,
    DateTimeOffset RefreshExpiresAtUtc);