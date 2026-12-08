using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Authorization;
using WorldMap.Domain.Entities;

namespace WorldMap.Application.Features.AccountRoles.Commands.UpdateAccountRoles;

public sealed class UpdateAccountRolesHandler(IAppDbContext db)
{
    public async Task<UpdateAccountRolesResult> HandleAsync(
        Guid actorAccountId,
        UpdateAccountRolesCommand command,
        CancellationToken cancellationToken)
    {
        var permissions = await GetActorPermissionsAsync(
            actorAccountId,
            cancellationToken);

        if (!permissions.Contains(PermissionCatalog.RolesAssign))
            return UpdateAccountRolesResult.Forbidden;

        var account = await db.Accounts.SingleOrDefaultAsync(
            account => account.Id == command.AccountId
                && account.DeletedAtUtc == null,
            cancellationToken);

        if (account is null)
            return UpdateAccountRolesResult.AccountNotFound;

        var requestedRoleIds = command.RoleIds.ToHashSet();

        var requestedRoles = await db.Roles
            .AsNoTracking()
            .Where(role => requestedRoleIds.Contains(role.Id))
            .ToListAsync(cancellationToken);

        if (requestedRoles.Count != requestedRoleIds.Count)
            return UpdateAccountRolesResult.RoleNotFound;

        var memberships = await db.AccountRoles
            .IgnoreQueryFilters()
            .Where(membership => membership.AccountId == account.Id)
            .ToDictionaryAsync(
                membership => membership.RoleId,
                cancellationToken);

        var rolesToAdd = requestedRoles
            .Where(role => !memberships.TryGetValue(role.Id, out var membership)
                || membership.DeletedAtUtc is not null)
            .ToList();

        var membershipsToRemove = memberships.Values
            .Where(membership => membership.DeletedAtUtc is null
                && !requestedRoleIds.Contains(membership.RoleId))
            .ToList();

        if (!permissions.Contains(PermissionCatalog.RolesAssignPrivileged))
        {
            if (rolesToAdd.Any(role => !IsStandardRole(role.Key)))
                return UpdateAccountRolesResult.Forbidden;

            var removedRoleIds = membershipsToRemove
                .Select(membership => membership.RoleId)
                .ToArray();

            if (removedRoleIds.Length > 0)
            {
                var removedRoleKeys = await db.Roles
                    .IgnoreQueryFilters()
                    .Where(role => removedRoleIds.Contains(role.Id))
                    .Select(role => role.Key)
                    .ToListAsync(cancellationToken);

                if (removedRoleKeys.Count != removedRoleIds.Length
                    || removedRoleKeys.Any(key => !IsStandardRole(key)))
                {
                    return UpdateAccountRolesResult.Forbidden;
                }
            }
        }

        if (rolesToAdd.Count == 0 && membershipsToRemove.Count == 0)
            return UpdateAccountRolesResult.Success;

        foreach (var role in rolesToAdd)
        {
            if (memberships.TryGetValue(role.Id, out var membership))
            {
                membership.DeletedAtUtc = null;
                membership.DeletedByAccountId = null;
            }
            else
            {
                db.AccountRoles.Add(new AccountRole
                {
                    AccountId = account.Id,
                    RoleId = role.Id
                });
            }
        }

        db.AccountRoles.RemoveRange(membershipsToRemove);

        var originalSecurityVersion = account.SecurityVersion;
        account.SecurityVersion = Guid.NewGuid();

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return UpdateAccountRolesResult.Success;
        }
        catch (DbUpdateConcurrencyException)
        {
            return UpdateAccountRolesResult.ConcurrentChange;
        }
        catch (DbUpdateException)
        {
            var accountChanged = await db.Accounts.AsNoTracking().AnyAsync(
                current => current.Id == account.Id
                    && current.SecurityVersion != originalSecurityVersion,
                cancellationToken);

            if (accountChanged)
                return UpdateAccountRolesResult.ConcurrentChange;

            throw;
        }
    }

    private async Task<HashSet<string>> GetActorPermissionsAsync(
        Guid actorAccountId,
        CancellationToken cancellationToken)
    {
        var keys = await (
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

        return keys.ToHashSet(StringComparer.Ordinal);
    }

    private static bool IsStandardRole(string key) =>
        key is "Member" or "Contributor" or "Editor";
}