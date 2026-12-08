using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Authorization;

namespace WorldMap.Application.Features.AccountRoles.Queries.GetAccountsByRole;

public sealed class GetAccountsByRoleHandler(IAppDbContext db)
{
    public async Task<GetAccountsByRoleResult> HandleAsync(
        Guid actorAccountId,
        GetAccountsByRoleQuery query,
        CancellationToken cancellationToken)
    {
        var canViewAccounts = await (
            from actor in db.Accounts
            join membership in db.AccountRoles
                on actor.Id equals membership.AccountId
            join actorRole in db.Roles
                on membership.RoleId equals actorRole.Id
            join rolePermission in db.RolePermissions
                on actorRole.Id equals rolePermission.RoleId
            join permission in db.Permissions
                on rolePermission.PermissionId equals permission.Id
            where actor.Id == actorAccountId
                && actor.Enabled
                && actor.Verified
                && actor.DeletedAtUtc == null
                && membership.DeletedAtUtc == null
                && actorRole.DeletedAtUtc == null
                && permission.DeletedAtUtc == null
                && permission.Key == PermissionCatalog.AccountsView
            select permission.Id)
            .AnyAsync(cancellationToken);

        if (!canViewAccounts)
            return new(GetAccountsByRoleStatus.Forbidden);

        var role = await db.Roles
            .AsNoTracking()
            .Where(item => item.Id == query.RoleId
                && item.DeletedAtUtc == null)
            .Select(item => new
            {
                item.Id,
                item.Key,
                item.Name
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (role is null)
            return new(GetAccountsByRoleStatus.RoleNotFound);

        var accountsQuery =
            from membership in db.AccountRoles
            join account in db.Accounts
                on membership.AccountId equals account.Id
            where membership.RoleId == role.Id
                && membership.DeletedAtUtc == null
                && account.DeletedAtUtc == null
            select account;

        var totalCount = await accountsQuery.CountAsync(cancellationToken);
        var offset = checked((query.Page - 1) * query.PageSize);

        var accounts = await accountsQuery
            .AsNoTracking()
            .OrderBy(account => account.NormalizedEmail)
            .ThenBy(account => account.Id)
            .Skip(offset)
            .Take(query.PageSize)
            .Select(account => new RoleAccountResponse(
                account.Id,
                account.FullName,
                account.Email,
                account.Enabled,
                account.Verified))
            .ToListAsync(cancellationToken);

        var response = new GetAccountsByRoleResponse(
            role.Id,
            role.Key,
            role.Name,
            query.Page,
            query.PageSize,
            totalCount,
            accounts);

        return new(GetAccountsByRoleStatus.Success, response);
    }
}