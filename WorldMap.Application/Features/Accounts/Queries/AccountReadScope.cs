using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Authorization;
using WorldMap.Domain.Entities;

namespace WorldMap.Application.Features.Accounts.Queries;

public sealed class AccountReadScope(IAppDbContext db)
{
    public async Task<IQueryable<Account>?> GetVisibleAccountsAsync(
        Guid actorAccountId,
        CancellationToken cancellationToken)
    {
        var actorRoles = await (
            from account in db.Accounts
            join link in db.AccountRoles on account.Id equals link.AccountId
            join role in db.Roles on link.RoleId equals role.Id
            where account.Id == actorAccountId &&
                  account.Enabled &&
                  account.Verified
            select new
            {
                role.Key,
                CanViewAccounts =
                    (from rolePermission in db.RolePermissions
                     join permission in db.Permissions
                         on rolePermission.PermissionId equals permission.Id
                     where rolePermission.RoleId == role.Id &&
                           permission.Key == PermissionCatalog.AccountsView
                     select permission.Id).Any()
            })
            .ToArrayAsync(cancellationToken);

        if (!actorRoles.Any(role => role.CanViewAccounts))
        {
            return null;
        }

        var accounts = db.Accounts.AsNoTracking();

        if (actorRoles.Any(role => role.Key == "SuperAdmin"))
        {
            return accounts;
        }

        if (!actorRoles.Any(role => role.Key == "Admin"))
        {
            return null;
        }

        string[] ordinaryRoles = ["Member", "Contributor", "Editor"];

        var assignedRoles =
            from link in db.AccountRoles
            join role in db.Roles on link.RoleId equals role.Id
            select new { link.AccountId, role.Key };

        return accounts.Where(account =>
            assignedRoles.Any(role => role.AccountId == account.Id) &&
            !assignedRoles.Any(role =>
                role.AccountId == account.Id &&
                !ordinaryRoles.Contains(role.Key)));
    }
}
