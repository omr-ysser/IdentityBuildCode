using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Domain.Entities;

namespace WorldMap.Application.Features.Roles.Commands.CreateRole;

public enum CreateRoleStatus
{
    Created,
    Forbidden,
    AlreadyExists
}

public sealed record CreateRoleResult(
    CreateRoleStatus Status,
    CreateRoleResponse? Role = null);

public sealed class CreateRoleHandler(IAppDbContext db)
{
    public const string SuperAdminRoleKey = "SuperAdmin";

    public async Task<CreateRoleResult> HandleAsync(
        Guid actorAccountId,
        CreateRoleCommand command,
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
                && role.Key == SuperAdminRoleKey
            select account.Id)
            .AnyAsync(cancellationToken);

        if (!isSuperAdmin)
            return new(CreateRoleStatus.Forbidden);

        var normalizedKey = command.Key.ToUpperInvariant();
        var normalizedName = command.Name.ToUpperInvariant();

        if (await RoleExistsAsync(normalizedKey, normalizedName, cancellationToken))
            return new(CreateRoleStatus.AlreadyExists);

        var newRole = new Role
        {
            Id = Guid.NewGuid(),
            Key = command.Key,
            Name = command.Name,
            NormalizedName = normalizedName
        };

        db.Roles.Add(newRole);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            if (await RoleExistsAsync(normalizedKey, normalizedName, cancellationToken))
                return new(CreateRoleStatus.AlreadyExists);

            throw;
        }

        return new(
            CreateRoleStatus.Created,
            new CreateRoleResponse(newRole.Id, newRole.Key, newRole.Name));
    }

    private Task<bool> RoleExistsAsync(
        string normalizedKey,
        string normalizedName,
        CancellationToken cancellationToken)
    {
        return db.Roles.IgnoreQueryFilters().AnyAsync(
            role => role.Key.ToUpper() == normalizedKey
                || role.NormalizedName == normalizedName,
            cancellationToken);
    }
}