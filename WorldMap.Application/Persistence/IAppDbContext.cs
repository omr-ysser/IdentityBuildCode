using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using WorldMap.Domain.Entities;

namespace WorldMap.Application.Abstractions.Persistence;

public interface IAppDbContext
{
    DatabaseFacade Database { get; }

    DbSet<Account> Accounts { get; }
    DbSet<Role> Roles { get; }
    DbSet<Permission> Permissions { get; }
    DbSet<AccountRole> AccountRoles { get; }
    DbSet<RolePermission> RolePermissions { get; }

    DbSet<AuthSession> AuthSessions { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<EmailChangeChallenge> EmailChangeChallenges { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}