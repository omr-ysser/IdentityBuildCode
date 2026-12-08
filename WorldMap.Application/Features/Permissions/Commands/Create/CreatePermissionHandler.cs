using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Features.Roles.Commands.CreateRole;
using WorldMap.Domain.Entities;

namespace WorldMap.Application.Features.Permissions.Commands.Create;

public enum CreatePermissionStatus
{
    Created,
    Forbidden,
    AlreadyExists
}

public sealed record CreatePermissionResult(
    CreatePermissionStatus Status,
    CreatePermissionResponse? Permission = null);

public sealed class CreatePermissionHandler(IAppDbContext db)
{
    public async Task<CreatePermissionResult> HandleAsync(
        Guid actorAccountId,
        CreatePermissionCommand command,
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
            return new(CreatePermissionStatus.Forbidden);

        var normalizedKey = command.Key.ToUpperInvariant();

        if (await KeyExistsAsync(normalizedKey, cancellationToken))
            return new(CreatePermissionStatus.AlreadyExists);

        var permission = new Permission
        {
            Key = command.Key,
            Name = command.Name,
            NormalizedName = command.Name.ToUpperInvariant()
        };

        db.Permissions.Add(permission);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            if (await KeyExistsAsync(normalizedKey, cancellationToken))
                return new(CreatePermissionStatus.AlreadyExists);

            throw;
        }

        return new(
            CreatePermissionStatus.Created,
            new CreatePermissionResponse(
                permission.Id,
                permission.Key,
                permission.Name));
    }

    private Task<bool> KeyExistsAsync(
        string normalizedKey,
        CancellationToken cancellationToken) =>
        db.Permissions
            .IgnoreQueryFilters()
            .AnyAsync(
                permission => permission.Key.ToUpper() == normalizedKey,
                cancellationToken);
}