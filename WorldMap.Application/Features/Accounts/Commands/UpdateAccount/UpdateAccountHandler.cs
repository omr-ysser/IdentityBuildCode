using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Authorization;

namespace WorldMap.Application.Features.Accounts.Commands.UpdateAccount;

public sealed class UpdateAccountHandler(IAppDbContext db)
{
    public async Task<UpdateAccountResponse> HandleAsync(
        Guid actorAccountId,
        UpdateAccountCommand command,
        CancellationToken cancellationToken)
    {
        var permissions = await AccountManagementAccess.GetActorPermissionsAsync(
            db, actorAccountId, cancellationToken);

        if (!permissions.Contains(PermissionCatalog.AccountsUpdate, StringComparer.Ordinal))
            return new(UpdateAccountStatus.Forbidden);

        var account = await db.Accounts.SingleOrDefaultAsync(
            candidate => candidate.Id == command.AccountId,
            cancellationToken);

        if (account is null)
            return new(UpdateAccountStatus.NotFound);

        var targetRoles = await AccountManagementAccess.GetTargetRolesAsync(
            db, account.Id, cancellationToken);

        var isPrivilegedTarget = targetRoles.Any(role => role is "Admin" or "SuperAdmin");
        var canManagePrivileged = permissions.Contains(
            PermissionCatalog.RolesAssignPrivileged,
            StringComparer.Ordinal);

        if (isPrivilegedTarget && !canManagePrivileged)
            return new(UpdateAccountStatus.Forbidden);

        account.FullName = command.FullName;

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return new(UpdateAccountStatus.Updated);
        }
        catch (DbUpdateConcurrencyException)
        {
            return new(UpdateAccountStatus.Conflict);
        }
    }
}