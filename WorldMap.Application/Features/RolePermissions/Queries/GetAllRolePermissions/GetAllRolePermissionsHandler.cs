using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Domain.Entities;

namespace WorldMap.Application.Features.RolePermissions.Queries.GetAllRolePermissions;

public sealed class GetAllRolePermissionsHandler(IAppDbContext db)
{
    private const string SuperAdminRoleKey = "SuperAdmin";

    public async Task<GetAllRolePermissionsResult> HandleAsync(
        Guid actorAccountId,
        GetAllRolePermissionsQuery query,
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
            return new GetAllRolePermissionsResult(
                GetAllRolePermissionsStatus.Forbidden);
        }

        var activeRoles = db.Roles
            .AsNoTracking()
            .Where(role => role.DeletedAtUtc == null);

        var activeAssignments =
            from link in db.RolePermissions.AsNoTracking()
            join role in activeRoles
                on link.RoleId equals role.Id
            join permission in db.Permissions.AsNoTracking()
                on link.PermissionId equals permission.Id
            where link.DeletedAtUtc == null && permission.DeletedAtUtc == null
            select new
            {
                link.RoleId,
                PermissionId = permission.Id,
                permission.Key,
                permission.Name
            };

        var matchingRoles = activeRoles;

        var search = query.Search?.Trim();

        if (!string.IsNullOrEmpty(search))
        {
            matchingRoles = matchingRoles.Where(role =>
                role.Name.Contains(search)
                || role.Key.Contains(search)
                || activeAssignments.Any(assignment =>
                    assignment.RoleId == role.Id
                    && (assignment.Name.Contains(search)
                        || assignment.Key.Contains(search))));
        }

        var roleSearch = query.RoleSearch?.Trim();

        if (!string.IsNullOrEmpty(roleSearch))
        {
            matchingRoles = matchingRoles.Where(role =>
                role.Name.Contains(roleSearch)
                || role.Key.Contains(roleSearch));
        }

        var permissionSearch = query.PermissionSearch?.Trim();
        var matchingAssignments = activeAssignments;

        if (query.PermissionId is Guid permissionId)
        {
            matchingAssignments = matchingAssignments.Where(
                assignment => assignment.PermissionId == permissionId);
        }

        if (!string.IsNullOrEmpty(permissionSearch))
        {
            matchingAssignments = matchingAssignments.Where(assignment =>
                assignment.Name.Contains(permissionSearch)
                || assignment.Key.Contains(permissionSearch));
        }

        if (query.PermissionId.HasValue || !string.IsNullOrEmpty(permissionSearch))
        {
            matchingRoles = matchingRoles.Where(role =>
                matchingAssignments.Any(assignment =>
                    assignment.RoleId == role.Id));
        }

        if (query.CreatedFromUtc is DateTimeOffset createdFrom)
        {
            matchingRoles = matchingRoles.Where(
                role => role.CreatedAtUtc >= createdFrom);
        }

        if (query.CreatedToUtc is DateTimeOffset createdTo)
        {
            matchingRoles = matchingRoles.Where(
                role => role.CreatedAtUtc <= createdTo);
        }

        var totalCount = await matchingRoles.CountAsync(cancellationToken);
        var skip = (query.Page - 1) * query.PageSize;

        if (skip >= totalCount)
        {
            return new GetAllRolePermissionsResult(
                GetAllRolePermissionsStatus.Success,
                new GetAllRolePermissionsResponse(
                    query.Page,
                    query.PageSize,
                    totalCount,
                    Array.Empty<RolePermissionsListItemResponse>()));
        }

        var sortBy = query.SortBy.Trim().ToLowerInvariant();
        var descending = string.Equals(
            query.SortDirection.Trim(),
            "desc",
            StringComparison.OrdinalIgnoreCase);

        IQueryable<Role> orderedRoles;

        if (sortBy == "permissionname")
        {
            var rolesWithPermissionSortKey = matchingRoles.Select(role => new
            {
                Role = role,
                FirstPermissionName = activeAssignments
                    .Where(assignment => assignment.RoleId == role.Id)
                    .OrderBy(assignment => assignment.Name)
                    .Select(assignment => assignment.Name)
                    .FirstOrDefault()
            });

            var rolesWithoutPermissionsLast = rolesWithPermissionSortKey
                .OrderBy(item => item.FirstPermissionName == null);

            var sortedRoles = descending
                ? rolesWithoutPermissionsLast
                    .ThenByDescending(item => item.FirstPermissionName)
                : rolesWithoutPermissionsLast
                    .ThenBy(item => item.FirstPermissionName);

            orderedRoles = sortedRoles
                .ThenBy(item => item.Role.Id)
                .Select(item => item.Role);
        }
        else
        {
            var sortedRoles = (sortBy, descending) switch
            {
                ("rolekey", true) => matchingRoles.OrderByDescending(role => role.Key),
                ("rolekey", false) => matchingRoles.OrderBy(role => role.Key),

                ("createdatutc", true) =>
                    matchingRoles.OrderByDescending(role => role.CreatedAtUtc),

                ("createdatutc", false) =>
                    matchingRoles.OrderBy(role => role.CreatedAtUtc),

                (_, true) => matchingRoles.OrderByDescending(role => role.Name),
                _ => matchingRoles.OrderBy(role => role.Name)
            };

            orderedRoles = sortedRoles.ThenBy(role => role.Id);
        }

        var pageRoles = await orderedRoles
            .Skip(skip)
            .Take(query.PageSize)
            .Select(role => new
            {
                RoleId = role.Id,
                role.Key,
                role.Name,
                role.CreatedAtUtc
            })
            .ToArrayAsync(cancellationToken);

        var pageRoleIds = pageRoles.Select(role => role.RoleId).ToArray();

        var pagePermissions = await activeAssignments
            .Where(assignment => pageRoleIds.Contains(assignment.RoleId))
            .OrderBy(assignment => assignment.Name)
            .ThenBy(assignment => assignment.Key)
            .ThenBy(assignment => assignment.PermissionId)
            .ToArrayAsync(cancellationToken);

        var permissionsByRole = pagePermissions.ToLookup(
            assignment => assignment.RoleId,
            assignment => new RolePermissionsListPermissionResponse(
                assignment.PermissionId,
                assignment.Key,
                assignment.Name));

        var roles = pageRoles
            .Select(role => new RolePermissionsListItemResponse(
                role.RoleId,
                role.Key,
                role.Name,
                role.CreatedAtUtc,
                permissionsByRole[role.RoleId].ToArray()))
            .ToArray();

        return new GetAllRolePermissionsResult(
            GetAllRolePermissionsStatus.Success,
            new GetAllRolePermissionsResponse(
                query.Page,
                query.PageSize,
                totalCount,
                roles));
    }
}