using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Authorization;

namespace WorldMap.Application.Features.AccountRoles.Commands.RemoveAccountRoles;

public sealed class RemoveAccountRolesHandler(IAppDbContext db)
{
    public async Task<RemoveAccountRolesResult> HandleAsync(
        Guid actorAccountId,
        RemoveAccountRolesCommand command,
        CancellationToken cancellationToken)
    {
        var permissionKeys = await (
            from actor in db.Accounts
            join membership in db.AccountRoles
                on actor.Id equals membership.AccountId
            join role in db.Roles
                on membership.RoleId equals role.Id
            join rolePermission in db.RolePermissions
                on role.Id equals rolePermission.RoleId
            join permission in db.Permissions
                on rolePermission.PermissionId equals permission.Id
            where actor.Id == actorAccountId
                && actor.Enabled
                && actor.Verified
                && actor.DeletedAtUtc == null
            select permission.Key)
            .Distinct()
            .ToListAsync(cancellationToken);

        var permissions = permissionKeys.ToHashSet(StringComparer.Ordinal);

        if (!permissions.Contains(PermissionCatalog.RolesAssign))
            return RemoveAccountRolesResult.Forbidden;

        var account = await db.Accounts.SingleOrDefaultAsync(
            account => account.Id == command.AccountId
                && account.DeletedAtUtc == null,
            cancellationToken);

        if (account is null)
            return RemoveAccountRolesResult.AccountNotFound;

        var requestedRoleIds = command.RoleIds.ToHashSet();

        var membershipsToRemove = await db.AccountRoles
            .Where(membership => membership.AccountId == account.Id
                && requestedRoleIds.Contains(membership.RoleId))
            .ToListAsync(cancellationToken);

        if (membershipsToRemove.Count == 0)
            return RemoveAccountRolesResult.Success;

        var roleIdsToRemove = membershipsToRemove
            .Select(membership => membership.RoleId)
            .ToHashSet();

        if (!permissions.Contains(PermissionCatalog.RolesAssignPrivileged))
        {
            // A soft-deleted role can still have an active membership row.
            var roleKeysToRemove = await db.Roles
                .IgnoreQueryFilters()
                .Where(role => roleIdsToRemove.Contains(role.Id))
                .Select(role => role.Key)
                .ToListAsync(cancellationToken);

            if (roleKeysToRemove.Count != roleIdsToRemove.Count
                || roleKeysToRemove.Any(key => !IsStandardRole(key)))
            {
                return RemoveAccountRolesResult.Forbidden;
            }
        }

        var activeRoleIds = await (
            from membership in db.AccountRoles
            join role in db.Roles on membership.RoleId equals role.Id
            where membership.AccountId == account.Id
            select membership.RoleId)
            .ToListAsync(cancellationToken);

        if (activeRoleIds.Count > 0
            && activeRoleIds.All(roleIdsToRemove.Contains))
        {
            return RemoveAccountRolesResult.LastActiveRole;
        }

        db.AccountRoles.RemoveRange(membershipsToRemove);
        account.SecurityVersion = Guid.NewGuid();

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return RemoveAccountRolesResult.Success;
        }
        catch (DbUpdateConcurrencyException)
        {
            return RemoveAccountRolesResult.ConcurrentChange;
        }
    }

    private static bool IsStandardRole(string key) =>
        key is "Member" or "Contributor" or "Editor";
}