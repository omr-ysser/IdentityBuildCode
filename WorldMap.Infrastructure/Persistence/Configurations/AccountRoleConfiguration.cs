using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorldMap.Domain.Entities;

namespace WorldMap.Infrastructure.Persistence.Configurations;

public sealed class AccountRoleConfiguration : IEntityTypeConfiguration<AccountRole>
{
    public void Configure(EntityTypeBuilder<AccountRole> builder)
    {
        builder.ToTable("AccountRoles");

        builder.HasKey(membership => new
        {
            membership.AccountId,
            membership.RoleId
        });

        builder.HasIndex(membership => membership.RoleId)
            .HasDatabaseName("IX_AccountRoles_RoleId");

        builder.HasOne<Account>()
            .WithMany()
            .HasForeignKey(membership => membership.AccountId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Role>()
            .WithMany()
            .HasForeignKey(membership => membership.RoleId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasQueryFilter(membership => membership.DeletedAtUtc == null);

        builder.Property(membership => membership.CreatedAtUtc)
            .HasPrecision(7)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(membership => membership.UpdatedAtUtc)
            .HasPrecision(7);

        builder.Property(membership => membership.DeletedAtUtc)
            .HasPrecision(7);
    }
}