using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Features.Roles.Commands.CreateRole;
using WorldMap.Domain.Entities;

namespace WorldMap.Application.Features.Roles.Queries.GetAll;

public sealed record GetAllRolesResult(
    bool IsForbidden,
    GetAllRolesResponse? Response = null);

public sealed class GetAllRolesHandler(IAppDbContext db)
{
    public async Task<GetAllRolesResult> HandleAsync(
        Guid actorAccountId,
        GetAllRolesQuery query,
        CancellationToken cancellationToken)
    {
        var isSuperAdmin = await (
            from account in db.Accounts
            join membership in db.AccountRoles
                on account.Id equals membership.AccountId
            join role in db.Roles
                on membership.RoleId equals role.Id
            where account.Id == actorAccountId
                && account.Enabled
                && role.Key == CreateRoleHandler.SuperAdminRoleKey
            select account.Id)
            .AnyAsync(cancellationToken);

        if (!isSuperAdmin)
            return new GetAllRolesResult(IsForbidden: true);

        var roles = db.Roles.AsNoTracking();

        roles = query.Status switch
        {
            RoleListStatus.Active => roles,
            RoleListStatus.Deleted => roles
                .IgnoreQueryFilters()
                .Where(role => role.DeletedAtUtc != null),
            RoleListStatus.All => roles.IgnoreQueryFilters(),
            _ => throw new ArgumentOutOfRangeException(nameof(query.Status))
        };

        var search = query.Search?.Trim();

        if (!string.IsNullOrEmpty(search))
        {
            var normalizedSearch = search.ToUpperInvariant();

            roles = roles.Where(role =>
                role.NormalizedName.Contains(normalizedSearch)
                || role.Key.ToUpper().Contains(normalizedSearch));
        }

        if (query.CreatedFromUtc is { } createdFromUtc)
            roles = roles.Where(role => role.CreatedAtUtc >= createdFromUtc);

        if (query.CreatedBeforeUtc is { } createdBeforeUtc)
            roles = roles.Where(role => role.CreatedAtUtc < createdBeforeUtc);

        var totalCount = await roles.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling((double)totalCount / query.PageSize);
        var offset = ((long)query.Page - 1) * query.PageSize;

        if (offset >= totalCount)
        {
            return new GetAllRolesResult(
                IsForbidden: false,
                Response: new GetAllRolesResponse(
                    Array.Empty<RoleListItemResponse>(),
                    query.Page,
                    query.PageSize,
                    totalCount,
                    totalPages));
        }

        var items = await ApplySorting(roles, query.SortBy, query.SortDirection)
            .ThenBy(role => role.Id)
            .Skip((int)offset)
            .Take(query.PageSize)
            .Select(role => new RoleListItemResponse(
                role.Id,
                role.Key,
                role.Name,
                role.CreatedAtUtc,
                role.UpdatedAtUtc,
                role.DeletedAtUtc))
            .ToListAsync(cancellationToken);

        return new GetAllRolesResult(
            IsForbidden: false,
            Response: new GetAllRolesResponse(
                items,
                query.Page,
                query.PageSize,
                totalCount,
                totalPages));
    }

    private static IOrderedQueryable<Role> ApplySorting(
        IQueryable<Role> roles,
        RoleSortBy sortBy,
        RoleSortDirection direction)
    {
        return (sortBy, direction) switch
        {
            (RoleSortBy.Name, RoleSortDirection.Asc) =>
                roles.OrderBy(role => role.Name),

            (RoleSortBy.Name, RoleSortDirection.Desc) =>
                roles.OrderByDescending(role => role.Name),

            (RoleSortBy.Key, RoleSortDirection.Asc) =>
                roles.OrderBy(role => role.Key),

            (RoleSortBy.Key, RoleSortDirection.Desc) =>
                roles.OrderByDescending(role => role.Key),

            (RoleSortBy.CreatedAtUtc, RoleSortDirection.Asc) =>
                roles.OrderBy(role => role.CreatedAtUtc),

            (RoleSortBy.CreatedAtUtc, RoleSortDirection.Desc) =>
                roles.OrderByDescending(role => role.CreatedAtUtc),

            (RoleSortBy.UpdatedAtUtc, RoleSortDirection.Asc) =>
                roles.OrderBy(role => role.UpdatedAtUtc == null)
                    .ThenBy(role => role.UpdatedAtUtc),

            (RoleSortBy.UpdatedAtUtc, RoleSortDirection.Desc) =>
                roles.OrderBy(role => role.UpdatedAtUtc == null)
                    .ThenByDescending(role => role.UpdatedAtUtc),

            _ => throw new ArgumentOutOfRangeException(
                nameof(sortBy),
                "Unsupported role sort options.")
        };
    }
}