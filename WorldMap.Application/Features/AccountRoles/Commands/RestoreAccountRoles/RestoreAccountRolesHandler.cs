using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Authorization;

namespace WorldMap.Application.Features.AccountRoles.Commands.RestoreAccountRoles;

public sealed class RestoreAccountRolesHandler(IAppDbContext db)
{
    public async Task<RestoreAccountRolesResult> HandleAsync(
        Guid actorAccountId,
        RestoreAccountRolesCommand command,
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
            return RestoreAccountRolesResult.Forbidden;

        var account = await db.Accounts.SingleOrDefaultAsync(
            item => item.Id == command.AccountId
                && item.DeletedAtUtc == null,
            cancellationToken);

        if (account is null)
            return RestoreAccountRolesResult.AccountNotFound;

        var requestedRoleIds = command.RoleIds.ToHashSet();

        var memberships = await db.AccountRoles
            .IgnoreQueryFilters()
            .Where(membership => membership.AccountId == account.Id
                && requestedRoleIds.Contains(membership.RoleId))
            .ToListAsync(cancellationToken);

        if (memberships.Count != requestedRoleIds.Count)
            return RestoreAccountRolesResult.MembershipNotFound;

        var activeRoleKeys = await db.Roles
            .AsNoTracking()
            .Where(role => requestedRoleIds.Contains(role.Id)
                && role.DeletedAtUtc == null)
            .Select(role => role.Key)
            .ToListAsync(cancellationToken);

        if (activeRoleKeys.Count != requestedRoleIds.Count)
            return RestoreAccountRolesResult.RoleUnavailable;

        if (!permissions.Contains(PermissionCatalog.RolesAssignPrivileged)
            && activeRoleKeys.Any(key => !IsStandardRole(key)))
        {
            return RestoreAccountRolesResult.Forbidden;
        }

        var membershipsToRestore = memberships
            .Where(membership => membership.DeletedAtUtc is not null)
            .ToList();

        if (membershipsToRestore.Count == 0)
            return RestoreAccountRolesResult.Success;

        foreach (var membership in membershipsToRestore)
        {
            membership.DeletedAtUtc = null;
            membership.DeletedByAccountId = null;
        }

        account.SecurityVersion = Guid.NewGuid();

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return RestoreAccountRolesResult.Success;
        }
        catch (DbUpdateConcurrencyException)
        {
            return RestoreAccountRolesResult.ConcurrentChange;
        }
    }

    private static bool IsStandardRole(string key) =>
        key is "Member" or "Contributor" or "Editor";
}