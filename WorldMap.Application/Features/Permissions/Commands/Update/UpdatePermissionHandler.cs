using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Features.Roles.Commands.CreateRole;

namespace WorldMap.Application.Features.Permissions.Commands.Update;

public sealed class UpdatePermissionHandler(IAppDbContext db)
{
    public async Task<UpdatePermissionResult> HandleAsync(
        Guid actorAccountId,
        UpdatePermissionCommand command,
        CancellationToken cancellationToken)
    {
        var isSuperAdmin = await (
            from account in db.Accounts
            join accountRole in db.AccountRoles
                on account.Id equals accountRole.AccountId
            join role in db.Roles
                on accountRole.RoleId equals role.Id
            where account.Id == actorAccountId
                && account.Enabled
                && role.Key == CreateRoleHandler.SuperAdminRoleKey
            select account.Id)
            .AnyAsync(cancellationToken);

        if (!isSuperAdmin)
            return new(UpdatePermissionStatus.Forbidden);

        var permission = await db.Permissions.SingleOrDefaultAsync(
            candidate => candidate.Id == command.PermissionId,
            cancellationToken);

        if (permission is null)
            return new(UpdatePermissionStatus.NotFound);

        permission.Name = command.Name;

        await db.SaveChangesAsync(cancellationToken);

        return new(
            UpdatePermissionStatus.Updated,
            new UpdatePermissionResponse(
                permission.Id,
                permission.Key,
                permission.Name));
    }
}