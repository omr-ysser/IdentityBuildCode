using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;

namespace WorldMap.Application.Features.Accounts.Queries;

public sealed class AccountResponseReader(IAppDbContext db)
{
    public async Task<AccountResponse[]> IncludeAsync(
        AccountResponse[] accounts,
        AccountInclude include,
        CancellationToken cancellationToken)
    {
        if (accounts.Length == 0 || include == AccountInclude.None)
        {
            return accounts;
        }

        var accountIds = accounts.Select(account => account.Id).ToArray();

        var roleRows = await (
            from link in db.AccountRoles
            join role in db.Roles on link.RoleId equals role.Id
            where accountIds.Contains(link.AccountId)
            select new { link.AccountId, RoleKey = role.Key })
            .ToArrayAsync(cancellationToken);

        var rolesByAccount = roleRows.ToLookup(
            row => row.AccountId, row => row.RoleKey);

        if (include == AccountInclude.Roles)
        {
            return accounts.Select(account => account with
            {
                Roles = SortKeys(rolesByAccount[account.Id])
            }).ToArray();
        }

        var permissionRows = await (
            from accountRole in db.AccountRoles
            join rolePermission in db.RolePermissions
                on accountRole.RoleId equals rolePermission.RoleId
            join permission in db.Permissions
                on rolePermission.PermissionId equals permission.Id
            where accountIds.Contains(accountRole.AccountId)
            select new
            {
                accountRole.AccountId,
                PermissionKey = permission.Key
            })
            .Distinct()
            .ToArrayAsync(cancellationToken);

        var permissionsByAccount = permissionRows.ToLookup(
            row => row.AccountId, row => row.PermissionKey);

        return accounts.Select(account => account with
        {
            Roles = SortKeys(rolesByAccount[account.Id]),
            Permissions = SortKeys(permissionsByAccount[account.Id])
        }).ToArray();
    }

    private static string[] SortKeys(IEnumerable<string> keys) =>
        keys.OrderBy(key => key, StringComparer.Ordinal).ToArray();
}