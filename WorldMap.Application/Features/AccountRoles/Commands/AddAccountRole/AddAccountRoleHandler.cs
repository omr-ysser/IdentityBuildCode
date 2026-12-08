using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Authorization;
using WorldMap.Domain.Entities;

namespace WorldMap.Application.Features.AccountRoles.Commands.AddAccountRole;

public sealed class AddAccountRoleHandler(IAppDbContext db)
{
    public async Task<AddAccountRoleResult> HandleAsync(
        Guid actorAccountId,
        AddAccountRoleCommand command,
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
            select permission.Key)
            .Distinct()
            .ToListAsync(cancellationToken);

        var permissions = permissionKeys.ToHashSet(StringComparer.Ordinal);

        if (!permissions.Contains(PermissionCatalog.RolesAssign))
            return AddAccountRoleResult.Forbidden;

        var account = await db.Accounts.SingleOrDefaultAsync(
            account => account.Id == command.AccountId
                && account.DeletedAtUtc == null,
            cancellationToken);

        if (account is null)
            return AddAccountRoleResult.AccountNotFound;

        var roleToAdd = await db.Roles
            .AsNoTracking()
            .SingleOrDefaultAsync(
                role => role.Id == command.RoleId,
                cancellationToken);

        if (roleToAdd is null)
            return AddAccountRoleResult.RoleNotFound;

        var isStandardRole = roleToAdd.Key is "Member" or "Contributor" or "Editor";

        if (!isStandardRole
            && !permissions.Contains(PermissionCatalog.RolesAssignPrivileged))
        {
            return AddAccountRoleResult.Forbidden;
        }

        var activeRoleIds = await (
            from membership in db.AccountRoles
            join role in db.Roles on membership.RoleId equals role.Id
            where membership.AccountId == account.Id
            select membership.RoleId)
            .ToListAsync(cancellationToken);

        if (activeRoleIds.Count == 0)
            return AddAccountRoleResult.AccountHasNoRoles;

        if (activeRoleIds.Contains(roleToAdd.Id))
            return AddAccountRoleResult.Success;

        db.AccountRoles.Add(new AccountRole
        {
            AccountId = account.Id,
            RoleId = roleToAdd.Id
        });

        var originalSecurityVersion = account.SecurityVersion;
        account.SecurityVersion = Guid.NewGuid();

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return AddAccountRoleResult.Success;
        }
        catch (DbUpdateConcurrencyException)
        {
            return AddAccountRoleResult.ConcurrentChange;
        }
        catch (DbUpdateException)
        {
            var accountChanged = await db.Accounts
                .AsNoTracking()
                .AnyAsync(
                    current => current.Id == account.Id
                        && current.SecurityVersion != originalSecurityVersion,
                    cancellationToken);

            if (accountChanged)
                return AddAccountRoleResult.ConcurrentChange;

            throw;
        }
    }
}