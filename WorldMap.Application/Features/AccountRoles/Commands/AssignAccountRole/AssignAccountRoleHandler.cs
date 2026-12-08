using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Authorization;
using WorldMap.Domain.Entities;

namespace WorldMap.Application.Features.AccountRoles.Commands.AssignAccountRole;

public sealed class AssignAccountRoleHandler(IAppDbContext db)
{
    public async Task<AssignAccountRoleResult> HandleAsync(
        Guid actorAccountId,
        AssignAccountRoleCommand command,
        CancellationToken cancellationToken)
    {
        var permissionKeys = await GetActorPermissionsAsync(
            actorAccountId,
            cancellationToken);

        if (!permissionKeys.Contains(PermissionCatalog.RolesAssign))
            return AssignAccountRoleResult.Forbidden;

        var account = await db.Accounts.SingleOrDefaultAsync(
            account => account.Id == command.AccountId
                && account.DeletedAtUtc == null,
            cancellationToken);

        if (account is null)
            return AssignAccountRoleResult.AccountNotFound;

        var role = await db.Roles
            .AsNoTracking()
            .SingleOrDefaultAsync(
                role => role.Id == command.RoleId,
                cancellationToken);

        if (role is null)
            return AssignAccountRoleResult.RoleNotFound;

        var isStandardRole = role.Key is "Member" or "Contributor" or "Editor";

        if (!isStandardRole
            && !permissionKeys.Contains(PermissionCatalog.RolesAssignPrivileged))
        {
            return AssignAccountRoleResult.Forbidden;
        }

        var activeRoleIds = await (
            from membership in db.AccountRoles
            join activeRole in db.Roles
                on membership.RoleId equals activeRole.Id
            where membership.AccountId == account.Id
            select membership.RoleId)
            .Take(2)
            .ToListAsync(cancellationToken);

        if (activeRoleIds.Count == 1 && activeRoleIds[0] == role.Id)
            return AssignAccountRoleResult.Success;

        if (activeRoleIds.Count > 0)
            return AssignAccountRoleResult.AccountAlreadyHasRoles;

        db.AccountRoles.Add(new AccountRole
        {
            AccountId = account.Id,
            RoleId = role.Id
        });

        var originalSecurityVersion = account.SecurityVersion;
        account.SecurityVersion = Guid.NewGuid();

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return AssignAccountRoleResult.Success;
        }
        catch (DbUpdateConcurrencyException)
        {
            return AssignAccountRoleResult.ConcurrentChange;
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
                return AssignAccountRoleResult.ConcurrentChange;

            throw;
        }
    }

    private async Task<HashSet<string>> GetActorPermissionsAsync(
        Guid actorAccountId,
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

        return permissionKeys.ToHashSet(StringComparer.Ordinal);
    }
}