using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Features.Roles.Commands.CreateRole;

namespace WorldMap.Application.Features.Roles.Queries.GetById;

public enum GetRoleByIdStatus
{
    Found,
    Forbidden,
    NotFound
}

public sealed record GetRoleByIdResult(
    GetRoleByIdStatus Status,
    GetRoleByIdResponse? Role = null);

public sealed class GetRoleByIdHandler(IAppDbContext db)
{
    public async Task<GetRoleByIdResult> HandleAsync(
        Guid actorAccountId,
        GetRoleByIdQuery query,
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
            return new(GetRoleByIdStatus.Forbidden);

        var roleDetails = await db.Roles
            .AsNoTracking()
            .Where(role => role.Id == query.RoleId)
            .Select(role => new GetRoleByIdResponse(
                role.Id,
                role.Key,
                role.Name,
                role.CreatedAtUtc,
                role.CreatedByAccountId,
                role.UpdatedAtUtc,
                role.UpdatedByAccountId,
                (
                    from link in db.RolePermissions
                    join permission in db.Permissions
                        on link.PermissionId equals permission.Id
                    where link.RoleId == role.Id
                    orderby permission.Key
                    select new RolePermissionResponse(
                        permission.Id,
                        permission.Key,
                        permission.Name)
                ).ToList()))
            .SingleOrDefaultAsync(cancellationToken);

        return roleDetails is null
            ? new(GetRoleByIdStatus.NotFound)
            : new(GetRoleByIdStatus.Found, roleDetails);
    }
}