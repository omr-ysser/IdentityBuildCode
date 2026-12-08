using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Authorization;

namespace WorldMap.Application.Features.AccountRoles.Queries.GetAccountRoles;

public sealed class GetAccountRolesHandler(IAppDbContext db)
{
    public async Task<GetAccountRolesResult> HandleAsync(
        Guid actorAccountId,
        GetAccountRolesQuery query,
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
                && (permission.Key == PermissionCatalog.RolesAssign
                    || permission.Key == PermissionCatalog.RolesAssignPrivileged)
            select permission.Key)
            .Distinct()
            .ToListAsync(cancellationToken);

        var permissions = permissionKeys.ToHashSet(StringComparer.Ordinal);

        if (!permissions.Contains(PermissionCatalog.RolesAssign))
            return new(GetAccountRolesStatus.Forbidden);

        var accountExists = await db.Accounts.AnyAsync(
            account => account.Id == query.AccountId
                && account.DeletedAtUtc == null,
            cancellationToken);

        if (!accountExists)
            return new(GetAccountRolesStatus.AccountNotFound);

        var memberships = db.AccountRoles
            .Where(membership => membership.AccountId == query.AccountId);

        memberships = query.DeletedOnly
            ? memberships.IgnoreQueryFilters()
                .Where(membership => membership.DeletedAtUtc != null)
            : memberships.Where(membership => membership.DeletedAtUtc == null);

        var assignedRoles = await (
            from membership in memberships
            join role in db.Roles on membership.RoleId equals role.Id
            where role.DeletedAtUtc == null
            orderby role.Name, role.Id
            select new AssignedAccountRoleResponse(
                role.Id,
                role.Key,
                role.Name))
            .ToListAsync(cancellationToken);

        var response = new GetAccountRolesResponse(
            query.AccountId,
            assignedRoles,
            permissions.Contains(PermissionCatalog.RolesAssignPrivileged));

        return new(GetAccountRolesStatus.Success, response);
    }
}