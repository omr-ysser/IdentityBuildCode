using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;

namespace WorldMap.Application.Features.RolePermissions.Queries.GetDeletedRolePermissions;

public sealed class GetDeletedRolePermissionsHandler(IAppDbContext db)
{
    private const string SuperAdminRoleKey = "SuperAdmin";

    public async Task<GetDeletedRolePermissionsResult> HandleAsync(
        Guid actorAccountId,
        GetDeletedRolePermissionsQuery query,
        CancellationToken cancellationToken)
    {
        var actorIsSuperAdmin = await (
            from account in db.Accounts
            join membership in db.AccountRoles
                on account.Id equals membership.AccountId
            join role in db.Roles
                on membership.RoleId equals role.Id
            where account.Id == actorAccountId
                && account.Enabled
                && account.DeletedAtUtc == null
                && membership.DeletedAtUtc == null
                && role.DeletedAtUtc == null
                && role.Key == SuperAdminRoleKey
            select account.Id
        ).AnyAsync(cancellationToken);

        if (!actorIsSuperAdmin)
        {
            return new GetDeletedRolePermissionsResult(
                GetDeletedRolePermissionsStatus.Forbidden);
        }

        var deletedAssignments =
            from link in db.RolePermissions.IgnoreQueryFilters()
            join permission in db.Permissions
                on link.PermissionId equals permission.Id
            where link.RoleId == query.RoleId
                && link.DeletedAtUtc != null
                && permission.DeletedAtUtc == null
            select new
            {
                link.RoleId,
                PermissionId = (Guid?)permission.Id,
                permission.Key,
                permission.Name,
                link.DeletedAtUtc,
                link.DeletedByAccountId
            };

        var rows = await (
            from role in db.Roles
            where role.Id == query.RoleId && role.DeletedAtUtc == null
            join assignment in deletedAssignments
                on role.Id equals assignment.RoleId into assignments
            from assignment in assignments.DefaultIfEmpty()
            orderby assignment.DeletedAtUtc descending,
                assignment.Name,
                assignment.PermissionId
            select new
            {
                assignment.PermissionId,
                assignment.Key,
                assignment.Name,
                assignment.DeletedAtUtc,
                assignment.DeletedByAccountId
            }
        ).ToListAsync(cancellationToken);

        if (rows.Count == 0)
        {
            return new GetDeletedRolePermissionsResult(
                GetDeletedRolePermissionsStatus.RoleNotFound);
        }

        var permissions = rows
            .Where(row => row.PermissionId.HasValue && row.DeletedAtUtc.HasValue)
            .Select(row => new DeletedRolePermissionItemResponse(
                row.PermissionId!.Value,
                row.Key!,
                row.Name!,
                row.DeletedAtUtc!.Value,
                row.DeletedByAccountId))
            .ToArray();

        return new GetDeletedRolePermissionsResult(
            GetDeletedRolePermissionsStatus.Success,
            new GetDeletedRolePermissionsResponse(query.RoleId, permissions));
    }
}