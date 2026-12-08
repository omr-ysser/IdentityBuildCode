using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using WorldMap.Infrastructure.Security;

namespace WorldMap.Api.Authentication;

public sealed class RefreshAccessTokenValidator(
    IOptionsMonitor<JwtBearerOptions> bearerOptions,
    TimeProvider timeProvider)
{
    public bool TryReadSession(
        string? accessToken,
        out Guid accountId,
        out Guid sessionId)
    {
        accountId = Guid.Empty;
        sessionId = Guid.Empty;

        var handler = new JwtSecurityTokenHandler
        {
            MapInboundClaims = false,
            MaximumTokenSizeInBytes = 16 * 1024
        };

        if (string.IsNullOrWhiteSpace(accessToken) ||
            !handler.CanReadToken(accessToken))
        {
            return false;
        }

        var parameters = bearerOptions
            .Get(JwtBearerDefaults.AuthenticationScheme)
            .TokenValidationParameters
            .Clone();

        parameters.LifetimeValidator = (notBefore, expires, _, settings) =>
        {
            var latestAllowedStart = timeProvider
                .GetUtcNow()
                .UtcDateTime
                .Add(settings.ClockSkew);

            return notBefore is DateTime start &&
                   expires is DateTime end &&
                   start <= end &&
                   start <= latestAllowedStart;
        };

        try
        {
            var principal = handler.ValidateToken(
                accessToken, parameters, out _);

            return Guid.TryParse(
                       principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value,
                       out accountId)
                   && Guid.TryParse(
                       principal.FindFirst(JwtAccessTokenIssuer.SessionClaim)?.Value,
                       out sessionId)
                   && accountId != Guid.Empty
                   && sessionId != Guid.Empty;
        }
        catch (SecurityTokenException)
        {
            return false;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }
}