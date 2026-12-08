using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;

namespace WorldMap.Application.Features.Auth.ChangeEmail.Managed;

public sealed class ChangeManagedEmailHandler(
    IAppDbContext db,
    TimeProvider timeProvider)
{
    public async Task<ChangeManagedEmailResult> HandleAsync(
        Guid actorAccountId,
        Guid targetAccountId,
        ChangeManagedEmailCommand command,
        CancellationToken cancellationToken)
    {
        var actorRoles = await (
            from actor in db.Accounts
            join link in db.AccountRoles on actor.Id equals link.AccountId
            join role in db.Roles on link.RoleId equals role.Id
            where actor.Id == actorAccountId && actor.Enabled && actor.Verified
            select role.Key)
            .ToArrayAsync(cancellationToken);

        var isSuperAdmin = actorRoles.Contains("SuperAdmin");

        if (!isSuperAdmin && !actorRoles.Contains("Admin"))
        {
            return ChangeManagedEmailResult.Forbidden;
        }

        var newEmail = command.NewEmail.Trim();
        var normalizedEmail = newEmail.ToUpperInvariant();

        await using var transaction =
            await db.Database.BeginTransactionAsync(cancellationToken);

        var lockedCount = await db.Accounts
            .Where(item => item.Id == targetAccountId)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    item => item.NormalizedEmail,
                    item => item.NormalizedEmail),
                cancellationToken);

        if (lockedCount == 0)
        {
            return ChangeManagedEmailResult.AccountNotFound;
        }

        var targetRoles = await (
            from link in db.AccountRoles
            join role in db.Roles on link.RoleId equals role.Id
            where link.AccountId == targetAccountId
            select role.Key)
            .ToArrayAsync(cancellationToken);

        var isManagedAccount = targetRoles.Any(role => role != "Member");
        var adminCanManageTarget = targetRoles.All(
            role => role is "Member" or "Contributor" or "Editor");

        if (!isManagedAccount || (!isSuperAdmin && !adminCanManageTarget))
        {
            return ChangeManagedEmailResult.Forbidden;
        }

        var target = await db.Accounts.SingleAsync(
            item => item.Id == targetAccountId, cancellationToken);

        if (target.NormalizedEmail == normalizedEmail)
        {
            return ChangeManagedEmailResult.SameEmail;
        }

        if (await db.Accounts.AnyAsync(
                item => item.Id != targetAccountId &&
                        item.NormalizedEmail == normalizedEmail,
                cancellationToken))
        {
            return ChangeManagedEmailResult.EmailAlreadyExists;
        }

        target.Email = newEmail;
        target.NormalizedEmail = normalizedEmail;
        target.Verified = false;

        await db.EmailChangeChallenges
            .Where(item => item.AccountId == targetAccountId)
            .ExecuteDeleteAsync(cancellationToken);

        var revokedAtUtc = timeProvider.GetUtcNow();

        await db.AuthSessions
            .Where(session => session.AccountId == targetAccountId &&
                              session.RevokedAtUtc == null)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    session => session.RevokedAtUtc,
                    (DateTimeOffset?)revokedAtUtc),
                cancellationToken);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync(cancellationToken);

            if (await db.Accounts.AnyAsync(
                    item => item.Id != targetAccountId &&
                            item.NormalizedEmail == normalizedEmail,
                    cancellationToken))
            {
                return ChangeManagedEmailResult.EmailAlreadyExists;
            }

            throw;
        }

        await transaction.CommitAsync(cancellationToken);

        return ChangeManagedEmailResult.Changed;
    }
}
