using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using WorldMap.Application.Abstractions.Security;

namespace WorldMap.Infrastructure.Security;

public sealed record AccessJwtSettings(
    string Issuer,
    string Audience,
    SymmetricSecurityKey SigningKey);

public sealed class JwtAccessTokenIssuer(
    AccessJwtSettings settings,
    TimeProvider timeProvider) : IAccessTokenIssuer
{
    public const string RoleClaim = "role";
    public const string PermissionClaim = "permission";
    public const string SessionClaim = "sid";

    public IssuedAccessToken Issue(
        Guid accountId,
        Guid sessionId,
        IReadOnlyCollection<string> roles,
        IReadOnlyCollection<string> permissions)
    {
        var now = timeProvider.GetUtcNow();
        var expiresAt = now.AddMinutes(15);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, accountId.ToString()),
            new(SessionClaim, sessionId.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(
                JwtRegisteredClaimNames.Iat,
                now.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture),
                ClaimValueTypes.Integer64)
        };

        claims.AddRange(roles.Select(role => new Claim(RoleClaim, role)));

        claims.AddRange(permissions.Select(
            permission => new Claim(PermissionClaim, permission)));

        var token = new JwtSecurityToken(
            issuer: settings.Issuer,
            audience: settings.Audience,
            claims: claims,
            notBefore: now.UtcDateTime,
            expires: expiresAt.UtcDateTime,
            signingCredentials: new SigningCredentials(
                settings.SigningKey,
                SecurityAlgorithms.HmacSha256));

        return new IssuedAccessToken(
            new JwtSecurityTokenHandler().WriteToken(token),
            expiresAt);
    }
}