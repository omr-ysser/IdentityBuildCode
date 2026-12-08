using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;

namespace WorldMap.Application.Features.RolePermissions.Queries.GetRolePermissions;

public sealed class GetRolePermissionsHandler(IAppDbContext db)
{
    private const string SuperAdminRoleKey = "SuperAdmin";

    public async Task<GetRolePermissionsResult> HandleAsync(
        Guid actorAccountId,
        GetRolePermissionsQuery query,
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
            return new GetRolePermissionsResult(
                GetRolePermissionsStatus.Forbidden);
        }

        var activeAssignments =
            from link in db.RolePermissions
            join permission in db.Permissions
                on link.PermissionId equals permission.Id
            where link.DeletedAtUtc == null
                && permission.DeletedAtUtc == null
            select new
            {
                link.RoleId,
                PermissionId = (Guid?)permission.Id,
                permission.Key,
                permission.Name
            };

        var rows = await (
            from role in db.Roles
            where role.Id == query.RoleId && role.DeletedAtUtc == null
            join assignment in activeAssignments
                on role.Id equals assignment.RoleId into assignments
            from assignment in assignments.DefaultIfEmpty()
            orderby assignment.Name, assignment.Key, assignment.PermissionId
            select new
            {
                assignment.PermissionId,
                assignment.Key,
                assignment.Name
            }
        ).ToListAsync(cancellationToken);

        if (rows.Count == 0)
        {
            return new GetRolePermissionsResult(
                GetRolePermissionsStatus.RoleNotFound);
        }

        var permissions = rows
            .Where(row => row.PermissionId.HasValue)
            .Select(row => new RolePermissionItemResponse(
                row.PermissionId!.Value,
                row.Key!,
                row.Name!))
            .ToArray();

        return new GetRolePermissionsResult(
            GetRolePermissionsStatus.Success,
            new GetRolePermissionsResponse(query.RoleId, permissions));
    }
}