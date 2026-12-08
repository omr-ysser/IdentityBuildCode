using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Abstractions.Security;
using WorldMap.Application.Features.Auth.Login;
using WorldMap.Domain.Entities;

namespace WorldMap.Application.Features.Auth.Sessions;

public sealed class AuthResponseFactory(
    IAppDbContext db,
    IAccessTokenIssuer tokenIssuer)
{
    public async Task<LoginResponse> CreateAsync(
        Account account,
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        var roleIds = db.AccountRoles
            .Where(link => link.AccountId == account.Id)
            .Select(link => link.RoleId);

        var roles = await db.Roles
            .Where(role => roleIds.Contains(role.Id))
            .Select(role => role.Key)
            .OrderBy(key => key)
            .ToArrayAsync(cancellationToken);

        var permissions = await (
            from link in db.RolePermissions
            join permission in db.Permissions
                on link.PermissionId equals permission.Id
            where roleIds.Contains(link.RoleId)
            select permission.Key)
            .Distinct()
            .OrderBy(key => key)
            .ToArrayAsync(cancellationToken);

        var accessToken = tokenIssuer.Issue(
            account.Id, sessionId, roles, permissions);

        return new LoginResponse(
            account.Id,
            account.Email,
            account.Verified,
            roles,
            permissions,
            "Bearer",
            accessToken.Value,
            accessToken.ExpiresAtUtc);
    }
}