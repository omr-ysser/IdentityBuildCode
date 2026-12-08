using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;

namespace WorldMap.Application.Features.RolePermissions.Queries.GetRolesByPermission;

public sealed class GetRolesByPermissionHandler(IAppDbContext db)
{
    private const string SuperAdminRoleKey = "SuperAdmin";

    public async Task<GetRolesByPermissionResult> HandleAsync(
        Guid actorAccountId,
        GetRolesByPermissionQuery query,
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
            return new GetRolesByPermissionResult(
                GetRolesByPermissionStatus.Forbidden);
        }

        var activePermission = db.Permissions.Where(permission =>
            permission.Id == query.PermissionId
            && permission.DeletedAtUtc == null);

        if (!await activePermission.AnyAsync(cancellationToken))
        {
            return new GetRolesByPermissionResult(
                GetRolesByPermissionStatus.PermissionNotFound);
        }

        var matchingRoles =
            from link in db.RolePermissions
            join permission in activePermission
                on link.PermissionId equals permission.Id
            join role in db.Roles
                on link.RoleId equals role.Id
            where link.DeletedAtUtc == null
                && role.DeletedAtUtc == null
            select new
            {
                RoleId = role.Id,
                role.Key,
                role.Name
            };

        var totalCount = await matchingRoles.CountAsync(cancellationToken);
        var skip = (query.Page - 1) * query.PageSize;

        var roles = await matchingRoles
            .OrderBy(role => role.Name)
            .ThenBy(role => role.Key)
            .ThenBy(role => role.RoleId)
            .Skip(skip)
            .Take(query.PageSize)
            .Select(role => new RoleByPermissionItemResponse(
                role.RoleId,
                role.Key,
                role.Name))
            .ToArrayAsync(cancellationToken);

        return new GetRolesByPermissionResult(
            GetRolesByPermissionStatus.Success,
            new GetRolesByPermissionResponse(
                query.PermissionId,
                query.Page,
                query.PageSize,
                totalCount,
                roles));
    }
}