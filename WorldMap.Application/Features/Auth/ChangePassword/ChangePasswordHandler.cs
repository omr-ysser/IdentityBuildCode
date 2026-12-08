using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Abstractions.Security;

namespace WorldMap.Application.Features.Auth.ChangePassword;

public enum ChangePasswordResult
{
    Changed,
    AccountUnavailable,
    InvalidCurrentPassword,
    CredentialsChanged
}

public sealed class ChangePasswordHandler(
    IAppDbContext db,
    IPasswordHasher passwordHasher,
    TimeProvider timeProvider)
{
    public async Task<ChangePasswordResult> HandleAsync(
        Guid accountId,
        ChangePasswordCommand command,
        CancellationToken cancellationToken)
    {
        var account = await db.Accounts
            .Where(item => item.Id == accountId && item.Enabled)
            .Select(item => new { item.PasswordHash, item.SecurityVersion })
            .SingleOrDefaultAsync(cancellationToken);

        if (account is null)
        {
            return ChangePasswordResult.AccountUnavailable;
        }

        if (!passwordHasher.Verify(command.CurrentPassword, account.PasswordHash))
        {
            return ChangePasswordResult.InvalidCurrentPassword;
        }

        var newPasswordHash = passwordHasher.Hash(command.NewPassword);
        var securityVersion = Guid.NewGuid();
        var now = timeProvider.GetUtcNow();

        await using var transaction =
            await db.Database.BeginTransactionAsync(cancellationToken);

        // Compare the original credentials so concurrent changes cannot overwrite them.
        var updatedCount = await db.Accounts
            .Where(item => item.Id == accountId &&
                           item.Enabled &&
                           item.SecurityVersion == account.SecurityVersion &&
                           item.PasswordHash == account.PasswordHash)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(item => item.PasswordHash, newPasswordHash)
                    .SetProperty(item => item.SecurityVersion, securityVersion)
                    .SetProperty(item => item.UpdatedAtUtc, (DateTimeOffset?)now)
                    .SetProperty(item => item.UpdatedByAccountId, (Guid?)accountId),
                cancellationToken);

        if (updatedCount == 0)
        {
            return ChangePasswordResult.CredentialsChanged;
        }

        await db.EmailChangeChallenges
            .Where(challenge => challenge.AccountId == accountId)
            .ExecuteDeleteAsync(cancellationToken);

        await db.AuthSessions
            .Where(session => session.AccountId == accountId &&
                              session.RevokedAtUtc == null)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    session => session.RevokedAtUtc, (DateTimeOffset?)now),
                cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return ChangePasswordResult.Changed;
    }
}