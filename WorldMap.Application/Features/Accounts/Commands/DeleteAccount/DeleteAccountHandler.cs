using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Authorization;

namespace WorldMap.Application.Features.Accounts.Commands.DeleteAccount;

public sealed class DeleteAccountHandler(IAppDbContext db)
{
    public async Task<DeleteAccountResponse> HandleAsync(
        Guid actorAccountId,
        DeleteAccountCommand command,
        CancellationToken cancellationToken)
    {
        var permissions = await AccountManagementAccess.GetActorPermissionsAsync(
            db, actorAccountId, cancellationToken);

        if (!permissions.Contains(PermissionCatalog.AccountsDelete, StringComparer.Ordinal)
            || actorAccountId == command.AccountId)
        {
            return new(DeleteAccountStatus.Forbidden);
        }

        var account = await db.Accounts.SingleOrDefaultAsync(
            candidate => candidate.Id == command.AccountId,
            cancellationToken);

        if (account is null)
            return new(DeleteAccountStatus.NotFound);

        var targetRoles = await AccountManagementAccess.GetTargetRolesAsync(
            db, account.Id, cancellationToken);

        if (targetRoles.Contains("SuperAdmin", StringComparer.Ordinal))
            return new(DeleteAccountStatus.Forbidden);

        var isAdmin = targetRoles.Contains("Admin", StringComparer.Ordinal);
        var canManagePrivileged = permissions.Contains(
            PermissionCatalog.RolesAssignPrivileged,
            StringComparer.Ordinal);

        if (isAdmin && !canManagePrivileged)
            return new(DeleteAccountStatus.Forbidden);

        db.Accounts.Remove(account);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return new(DeleteAccountStatus.Deleted);
        }
        catch (DbUpdateConcurrencyException)
        {
            return new(DeleteAccountStatus.Conflict);
        }
    }
}
