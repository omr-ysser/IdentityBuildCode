using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Abstractions.Security;
using WorldMap.Application.Features.Auth.Sessions;
using WorldMap.Domain.Entities;

namespace WorldMap.Application.Features.Auth.Login;

public sealed class LoginHandler(
    IAppDbContext db,
    IPasswordHasher passwordHasher,
    AuthResponseFactory responseFactory,
    TimeProvider timeProvider)
{
    public async Task<AuthGrant?> HandleAsync(
        LoginCommand command,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = command.Email.Trim().ToUpperInvariant();

        var account = await db.Accounts
            .AsNoTracking()
            .SingleOrDefaultAsync(
                account => account.NormalizedEmail == normalizedEmail,
                cancellationToken);

        if (account is null ||
            !account.Enabled ||
            !passwordHasher.Verify(command.Password, account.PasswordHash))
        {
            return null;
        }

        var session = new AuthSession
        {
            Id = Guid.NewGuid(),
            AccountId = account.Id,
            ExpiresAtUtc = timeProvider.GetUtcNow().AddDays(7)
        };

        var refreshToken = RefreshTokenGenerator.Generate();

        var response = await responseFactory.CreateAsync(
            account, session.Id, cancellationToken);

        db.AuthSessions.Add(session);
        db.RefreshTokens.Add(new RefreshToken
        {
            SessionId = session.Id,
            Digest = RefreshTokenGenerator.GetDigest(refreshToken)
        });

        await db.SaveChangesAsync(cancellationToken);

        return new AuthGrant(response, refreshToken, session.ExpiresAtUtc);
    }
}