using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Authorization;
using WorldMap.Domain.Entities;

namespace WorldMap.Application.Features.AccountRoles.Commands.ReplaceAccountRoles;

public sealed class ReplaceAccountRolesHandler(IAppDbContext db)
{
    public async Task<ReplaceAccountRolesResult> HandleAsync(
        Guid actorAccountId,
        ReplaceAccountRolesCommand command,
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
                && membership.DeletedAtUtc == null
                && role.DeletedAtUtc == null
            select permission.Key)
            .Distinct()
            .ToListAsync(cancellationToken);

        var permissions = permissionKeys.ToHashSet(StringComparer.Ordinal);

        if (!permissions.Contains(PermissionCatalog.RolesAssign))
            return ReplaceAccountRolesResult.Forbidden;

        var account = await db.Accounts.SingleOrDefaultAsync(
            item => item.Id == command.AccountId
                && item.DeletedAtUtc == null,
            cancellationToken);

        if (account is null)
            return ReplaceAccountRolesResult.AccountNotFound;

        // ExecuteAsync validates every replacement before calling the handler.
        var replacements = command.Replacements
            .OfType<AccountRoleReplacement>()
            .ToArray();

        var oldRoleIds = replacements.Select(item => item.OldRoleId).ToHashSet();
        var newRoleIds = replacements.Select(item => item.NewRoleId).ToHashSet();

        var memberships = await db.AccountRoles
            .IgnoreQueryFilters()
            .Where(membership => membership.AccountId == account.Id)
            .ToDictionaryAsync(
                membership => membership.RoleId,
                cancellationToken);

        var roleIdsToLoad = memberships.Keys.Concat(newRoleIds).ToHashSet();

        var activeRoles = await db.Roles
            .AsNoTracking()
            .Where(role => roleIdsToLoad.Contains(role.Id)
                && role.DeletedAtUtc == null)
            .ToDictionaryAsync(role => role.Id, cancellationToken);

        var currentRoleIds = memberships.Values
            .Where(membership => membership.DeletedAtUtc == null
                && activeRoles.ContainsKey(membership.RoleId))
            .Select(membership => membership.RoleId)
            .ToHashSet();

        if (!oldRoleIds.IsSubsetOf(currentRoleIds))
            return ReplaceAccountRolesResult.OldRoleNotAssigned;

        if (newRoleIds.Any(id => !activeRoles.ContainsKey(id)))
            return ReplaceAccountRolesResult.NewRoleNotFound;

        if (!permissions.Contains(PermissionCatalog.RolesAssignPrivileged)
            && oldRoleIds.Concat(newRoleIds)
                .Any(id => !IsStandardRole(activeRoles[id].Key)))
        {
            return ReplaceAccountRolesResult.Forbidden;
        }

        var unchangedRoleIds = currentRoleIds.Except(oldRoleIds).ToHashSet();

        if (unchangedRoleIds.Overlaps(newRoleIds))
            return ReplaceAccountRolesResult.NewRoleAlreadyAssigned;

        var roleIdsToRemove = oldRoleIds.Except(newRoleIds).ToArray();
        var roleIdsToAdd = newRoleIds.Except(currentRoleIds).ToArray();

        if (roleIdsToRemove.Length == 0 && roleIdsToAdd.Length == 0)
            return ReplaceAccountRolesResult.Success;

        foreach (var roleId in roleIdsToAdd)
        {
            if (memberships.TryGetValue(roleId, out var membership))
            {
                membership.DeletedAtUtc = null;
                membership.DeletedByAccountId = null;
            }
            else
            {
                db.AccountRoles.Add(new AccountRole
                {
                    AccountId = account.Id,
                    RoleId = roleId
                });
            }
        }

        db.AccountRoles.RemoveRange(
            roleIdsToRemove.Select(roleId => memberships[roleId]));

        var originalSecurityVersion = account.SecurityVersion;
        account.SecurityVersion = Guid.NewGuid();

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return ReplaceAccountRolesResult.Success;
        }
        catch (DbUpdateConcurrencyException)
        {
            return ReplaceAccountRolesResult.ConcurrentChange;
        }
        catch (DbUpdateException)
        {
            var accountChanged = await db.Accounts
                .AsNoTracking()
                .AnyAsync(
                    item => item.Id == account.Id
                        && item.SecurityVersion != originalSecurityVersion,
                    cancellationToken);

            if (accountChanged)
                return ReplaceAccountRolesResult.ConcurrentChange;

            throw;
        }
    }

    private static bool IsStandardRole(string key) =>
        key is "Member" or "Contributor" or "Editor";
}