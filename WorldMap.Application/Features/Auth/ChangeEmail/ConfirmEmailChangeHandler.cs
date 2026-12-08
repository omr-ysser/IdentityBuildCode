using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Features.Auth.Sessions;

namespace WorldMap.Application.Features.Auth.ChangeEmail;

public sealed class ConfirmEmailChangeHandler(
    IAppDbContext db,
    TimeProvider timeProvider)
{
    public async Task<ChangeEmailResult> HandleAsync(
        Guid accountId,
        ConfirmEmailChangeCommand command,
        CancellationToken cancellationToken)
    {
        var token = command.Token?.Trim();

        if (token is null || token.Length != RefreshTokenGenerator.Length)
        {
            return ChangeEmailResult.InvalidToken;
        }

        var digest = RefreshTokenGenerator.GetDigest(token);

        await using var transaction =
            await db.Database.BeginTransactionAsync(cancellationToken);

        var lockedCount = await db.Accounts
            .Where(item => item.Id == accountId && item.Enabled)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    item => item.NormalizedEmail,
                    item => item.NormalizedEmail),
                cancellationToken);

        if (lockedCount == 0)
        {
            return ChangeEmailResult.InvalidCredentials;
        }

        if (!await MemberEmailChangeAccess.IsAllowedAsync(
                db, accountId, cancellationToken))
        {
            return ChangeEmailResult.Forbidden;
        }

        var now = timeProvider.GetUtcNow();

        var challenge = db.EmailChangeChallenges.Where(item =>
            item.AccountId == accountId &&
            item.Digest == digest &&
            item.ExpiresAtUtc > now);

        var newEmail = await challenge
            .Select(item => item.TargetEmail)
            .SingleOrDefaultAsync(cancellationToken);

        if (newEmail is null)
        {
            return ChangeEmailResult.InvalidToken;
        }

        var normalizedEmail = newEmail.ToUpperInvariant();

        if (await db.Accounts.AnyAsync(
                item => item.Id != accountId &&
                        item.NormalizedEmail == normalizedEmail,
                cancellationToken))
        {
            return ChangeEmailResult.EmailAlreadyExists;
        }

        var account = await db.Accounts.SingleAsync(
            item => item.Id == accountId, cancellationToken);

        account.Email = newEmail;
        account.NormalizedEmail = normalizedEmail;
        account.Verified = true;

        if (await challenge.ExecuteDeleteAsync(cancellationToken) != 1)
        {
            return ChangeEmailResult.InvalidToken;
        }

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync(cancellationToken);

            if (await db.Accounts.AnyAsync(
                    item => item.Id != accountId &&
                            item.NormalizedEmail == normalizedEmail,
                    cancellationToken))
            {
                return ChangeEmailResult.EmailAlreadyExists;
            }

            throw;
        }

        await transaction.CommitAsync(cancellationToken);

        return ChangeEmailResult.Success;
    }
}
