using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using WorldMap.Application.Abstractions.Security;
using WorldMap.Infrastructure.Security;

namespace WorldMap.Api.Authentication;

public static class WorldMapAuthentication
{
    public const string LoginRateLimit = "auth-login";

    public static IServiceCollection AddWorldMapSessions(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwt = configuration.GetSection("Jwt");

        var key = Convert.FromBase64String(
            jwt["SigningKey"]
            ?? throw new InvalidOperationException("Jwt:SigningKey is missing."));

        if (key.Length < 32)
        {
            throw new InvalidOperationException(
                "Jwt:SigningKey must contain at least 32 bytes.");
        }

        var settings = new AccessJwtSettings(
            jwt["Issuer"]
                ?? throw new InvalidOperationException("Jwt:Issuer is missing."),
            jwt["Audience"]
                ?? throw new InvalidOperationException("Jwt:Audience is missing."),
            new SymmetricSecurityKey(key));

        services.AddSingleton(settings);
        services.AddSingleton<IAccessTokenIssuer, JwtAccessTokenIssuer>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = settings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = settings.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = settings.SigningKey,
                    ValidateLifetime = true,
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    NameClaimType = "sub",
                    RoleClaimType = JwtAccessTokenIssuer.RoleClaim,
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
            });

        services.AddAuthorization();

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.AddPolicy(LoginRateLimit, context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 10,
                        Window = TimeSpan.FromMinutes(1)
                    }));
        });

        return services;
    }
}