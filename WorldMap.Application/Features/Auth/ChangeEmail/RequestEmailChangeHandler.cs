using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Abstractions.Security;

namespace WorldMap.Application.Features.Auth.ChangeEmail;

public sealed class RequestEmailChangeHandler(
    IAppDbContext db,
    IPasswordHasher passwordHasher)
{
    public async Task<ChangeEmailResult> HandleAsync(
        Guid accountId,
        RequestEmailChangeCommand command,
        CancellationToken cancellationToken)
    {
        var newEmail = command.NewEmail.Trim();
        var normalizedEmail = newEmail.ToUpperInvariant();

        var passwordHash = await db.Accounts
            .Where(account => account.Id == accountId && account.Enabled)
            .Select(account => account.PasswordHash)
            .SingleOrDefaultAsync(cancellationToken);

        if (passwordHash is null ||
            !passwordHasher.Verify(command.CurrentPassword, passwordHash))
        {
            return ChangeEmailResult.InvalidCredentials;
        }

        await using var transaction =
            await db.Database.BeginTransactionAsync(cancellationToken);

        // Serialize changes to this account and recheck the credentials.
        var lockedCount = await db.Accounts
            .Where(account => account.Id == accountId &&
                              account.Enabled &&
                              account.PasswordHash == passwordHash)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    account => account.NormalizedEmail,
                    account => account.NormalizedEmail),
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

        var account = await db.Accounts.SingleAsync(
            item => item.Id == accountId,
            cancellationToken);

        if (account.NormalizedEmail == normalizedEmail)
        {
            return ChangeEmailResult.SameEmail;
        }

        if (await db.Accounts.AnyAsync(
                item => item.Id != accountId &&
                        item.NormalizedEmail == normalizedEmail,
                cancellationToken))
        {
            return ChangeEmailResult.EmailAlreadyExists;
        }

        account.Email = newEmail;
        account.NormalizedEmail = normalizedEmail;
        account.Verified = false;

        // Remove any pending confirmation created by the old flow.
        await db.EmailChangeChallenges
            .Where(challenge => challenge.AccountId == accountId)
            .ExecuteDeleteAsync(cancellationToken);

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