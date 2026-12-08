using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Domain.Entities;
using EfDbContext = Microsoft.EntityFrameworkCore.DbContext;

namespace WorldMap.Infrastructure.Persistence;

public sealed class DbContext : EfDbContext, IAppDbContext
{
    public DbContext(DbContextOptions<DbContext> options) : base(options)
    {
        ChangeTracker.CascadeDeleteTiming = CascadeTiming.OnSaveChanges;
    }

    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<AccountRole> AccountRoles => Set<AccountRole>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();

    public DbSet<AuthSession> AuthSessions => Set<AuthSession>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<EmailChangeChallenge> EmailChangeChallenges =>
        Set<EmailChangeChallenge>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(DbContext).Assembly);
    }
}