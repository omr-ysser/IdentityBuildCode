using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Features.Roles.Commands.CreateRole;

namespace WorldMap.Application.Features.Roles.Commands.DeleteRole;

public enum DeleteRoleStatus
{
    Deleted,
    Forbidden,
    NotFound,
    ProtectedRole,
    RoleInUse
}

public sealed class DeleteRoleHandler(IAppDbContext db)
{
    public async Task<DeleteRoleStatus> HandleAsync(
        Guid actorAccountId,
        DeleteRoleCommand command,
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
            return DeleteRoleStatus.Forbidden;

        var targetRole = await db.Roles.SingleOrDefaultAsync(
            role => role.Id == command.RoleId,
            cancellationToken);

        if (targetRole is null)
            return DeleteRoleStatus.NotFound;

        if (targetRole.Key.ToUpperInvariant() is
            "MEMBER" or "CONTRIBUTOR" or "EDITOR" or "ADMIN" or "SUPERADMIN")
        {
            return DeleteRoleStatus.ProtectedRole;
        }

        var isAssigned = await db.AccountRoles.AnyAsync(
            membership => membership.RoleId == targetRole.Id,
            cancellationToken);

        if (isAssigned)
            return DeleteRoleStatus.RoleInUse;

        db.Roles.Remove(targetRole);
        await db.SaveChangesAsync(cancellationToken);

        return DeleteRoleStatus.Deleted;
    }
}