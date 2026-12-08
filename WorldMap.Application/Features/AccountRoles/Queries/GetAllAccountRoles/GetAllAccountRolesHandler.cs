using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Authorization;

namespace WorldMap.Application.Features.AccountRoles.Queries.GetAllAccountRoles;

public sealed class GetAllAccountRolesHandler(IAppDbContext db)
{
    public async Task<GetAllAccountRolesResponse?> HandleAsync(
        Guid actorAccountId,
        GetAllAccountRolesQuery query,
        CancellationToken cancellationToken)
    {
        var activeAccountRoles =
            from membership in db.AccountRoles.AsNoTracking()
            join role in db.Roles.AsNoTracking()
                on membership.RoleId equals role.Id
            where membership.DeletedAtUtc == null
                && role.DeletedAtUtc == null
            select new
            {
                membership.AccountId,
                RoleId = role.Id,
                role.Key,
                role.Name
            };

        var canViewAccounts = await (
            from actor in db.Accounts
            join role in activeAccountRoles on actor.Id equals role.AccountId
            join rolePermission in db.RolePermissions
                on role.RoleId equals rolePermission.RoleId
            join permission in db.Permissions
                on rolePermission.PermissionId equals permission.Id
            where actor.Id == actorAccountId
                && actor.Enabled
                && actor.Verified
                && actor.DeletedAtUtc == null
                && permission.DeletedAtUtc == null
                && permission.Key == PermissionCatalog.AccountsView
            select permission.Id)
            .AnyAsync(cancellationToken);

        if (!canViewAccounts)
            return null;

        var accounts = db.Accounts.AsNoTracking()
            .Where(account => account.DeletedAtUtc == null);

        if (query.Enabled is bool enabled)
            accounts = accounts.Where(account => account.Enabled == enabled);

        if (query.Verified is bool verified)
            accounts = accounts.Where(account => account.Verified == verified);

        if (query.AccountSearch?.Trim() is { Length: > 0 } accountSearch)
        {
            accounts = accounts.Where(account =>
                (account.FullName != null && account.FullName.Contains(accountSearch))
                || account.Email.Contains(accountSearch));
        }

        if (query.Search?.Trim() is { Length: > 0 } search)
        {
            accounts = accounts.Where(account =>
                (account.FullName != null && account.FullName.Contains(search))
                || account.Email.Contains(search)
                || activeAccountRoles.Any(role =>
                    role.AccountId == account.Id
                    && (role.Name.Contains(search) || role.Key.Contains(search))));
        }

        var matchingRoles = activeAccountRoles;

        if (query.RoleId is Guid roleId)
            matchingRoles = matchingRoles.Where(role => role.RoleId == roleId);

        var roleSearch = query.RoleSearch?.Trim();

        if (!string.IsNullOrEmpty(roleSearch))
        {
            matchingRoles = matchingRoles.Where(role =>
                role.Name.Contains(roleSearch) || role.Key.Contains(roleSearch));
        }

        if (query.RoleId.HasValue || !string.IsNullOrEmpty(roleSearch))
        {
            accounts = accounts.Where(account => matchingRoles.Any(role =>
                role.AccountId == account.Id));
        }

        var totalCount = await accounts.CountAsync(cancellationToken);

        var sortBy = query.SortBy.Trim().ToLowerInvariant();
        var descending = string.Equals(
            query.SortDirection.Trim(),
            "desc",
            StringComparison.OrdinalIgnoreCase);

        var rows = accounts.Select(account => new
        {
            account.Id,
            account.FullName,
            account.Email,
            account.NormalizedEmail,
            account.Enabled,
            account.Verified,
            account.CreatedAtUtc,
            FirstRoleName = sortBy == "role"
                ? activeAccountRoles
                    .Where(role => role.AccountId == account.Id)
                    .OrderBy(role => role.Name)
                    .ThenBy(role => role.RoleId)
                    .Select(role => role.Name)
                    .FirstOrDefault()
                : null
        });

        var orderedRows = (sortBy, descending) switch
        {
            ("fullname", false) => rows.OrderBy(row => row.FullName),
            ("fullname", true) => rows.OrderByDescending(row => row.FullName),
            ("createdat", false) => rows.OrderBy(row => row.CreatedAtUtc),
            ("createdat", true) => rows.OrderByDescending(row => row.CreatedAtUtc),

            ("role", false) => rows
                .OrderBy(row => row.FirstRoleName == null)
                .ThenBy(row => row.FirstRoleName),

            ("role", true) => rows
                .OrderBy(row => row.FirstRoleName == null)
                .ThenByDescending(row => row.FirstRoleName),

            (_, true) => rows.OrderByDescending(row => row.NormalizedEmail),
            _ => rows.OrderBy(row => row.NormalizedEmail)
        };

        var offset = checked((query.Page - 1) * query.PageSize);

        var pageRows = await orderedRows
            .ThenBy(row => row.Id)
            .Skip(offset)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        if (pageRows.Count == 0)
        {
            return new GetAllAccountRolesResponse(
                query.Page,
                query.PageSize,
                totalCount,
                Array.Empty<AccountWithRolesListItem>());
        }

        var pageAccountIds = pageRows.Select(row => row.Id).ToArray();

        var roleRows = await activeAccountRoles
            .Where(role => pageAccountIds.Contains(role.AccountId))
            .OrderBy(role => role.Name)
            .ThenBy(role => role.RoleId)
            .ToListAsync(cancellationToken);

        var rolesByAccount = roleRows.ToLookup(
            role => role.AccountId,
            role => new AccountRoleListItem(role.RoleId, role.Key, role.Name));

        var results = pageRows.Select(row => new AccountWithRolesListItem(
            row.Id,
            row.FullName,
            row.Email,
            row.Enabled,
            row.Verified,
            row.CreatedAtUtc,
            rolesByAccount[row.Id].ToArray()))
            .ToArray();

        return new GetAllAccountRolesResponse(
            query.Page,
            query.PageSize,
            totalCount,
            results);
    }
}