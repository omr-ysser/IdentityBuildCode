using FluentValidation;
using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Features.Auth.Sessions;
using WorldMap.Domain.Entities;

namespace WorldMap.Application.Features.Auth.Refresh;

public sealed class RefreshHandler(
    IAppDbContext db,
    AuthResponseFactory responseFactory,
    TimeProvider timeProvider,
    IValidator<RefreshCommand> validator)
{
    public async Task<AuthGrant?> HandleAsync(
        RefreshCommand command,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(
            command, cancellationToken);

        if (!validation.IsValid || command.RefreshToken is not string rawToken)
        {
            return null;
        }

        var digest = RefreshTokenGenerator.GetDigest(rawToken);

        var session = await (
            from token in db.RefreshTokens
            join authSession in db.AuthSessions
                on token.SessionId equals authSession.Id
            where token.Digest == digest
            select new
            {
                authSession.Id,
                authSession.AccountId,
                authSession.ExpiresAtUtc
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (session is null)
        {
            return null;
        }

        await using var transaction =
            await db.Database.BeginTransactionAsync(cancellationToken);

        var now = timeProvider.GetUtcNow();

        // Serialize refresh requests for the same session in SQL Server.
        var activeSessionCount = await db.AuthSessions
            .Where(item =>
                item.Id == session.Id &&
                item.RevokedAtUtc == null &&
                item.ExpiresAtUtc > now)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    item => item.ExpiresAtUtc,
                    item => item.ExpiresAtUtc),
                cancellationToken);

        now = timeProvider.GetUtcNow();

        if (activeSessionCount == 0 || session.ExpiresAtUtc <= now)
        {
            return null;
        }

        var claimedTokenCount = await db.RefreshTokens
            .Where(token =>
                token.Digest == digest &&
                token.SessionId == session.Id &&
                token.UsedAtUtc == null)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    token => token.UsedAtUtc,
                    (DateTimeOffset?)now),
                cancellationToken);

        if (claimedTokenCount == 0)
        {
            // Reusing a refresh token revokes its session.
            await db.AuthSessions
                .Where(item => item.Id == session.Id)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(
                        item => item.RevokedAtUtc,
                        (DateTimeOffset?)now),
                    cancellationToken);

            await transaction.CommitAsync(cancellationToken);
            return null;
        }

        var account = await db.Accounts
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.Id == session.AccountId && item.Enabled,
                cancellationToken);

        if (account is null)
        {
            return null;
        }

        var response = await responseFactory.CreateAsync(
            account, session.Id, cancellationToken);

        var replacement = RefreshTokenGenerator.Generate();

        db.RefreshTokens.Add(new RefreshToken
        {
            SessionId = session.Id,
            Digest = RefreshTokenGenerator.GetDigest(replacement)
        });

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new AuthGrant(
            response,
            replacement,
            session.ExpiresAtUtc);
    }
}