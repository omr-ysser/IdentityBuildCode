using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorldMap.Domain.Entities;

namespace WorldMap.Infrastructure.Persistence.Configurations;

public sealed class PermissionConfiguration
    : IEntityTypeConfiguration<Permission>
{
    internal static readonly Guid ManageOwnPermissionId =
        new("ac15b942-df71-4d2a-ad42-15e875b76813");

    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ToTable("Permissions", table =>
        {
            table.HasCheckConstraint(
                "CK_Permissions_RequiredText",
                "LEN(LTRIM(RTRIM([Key]))) > 0 AND " +
                "LEN(LTRIM(RTRIM([Name]))) > 0 AND " +
                "LEN(LTRIM(RTRIM([NormalizedName]))) > 0");
        });

        builder.HasKey(permission => permission.Id);

        builder.Property(permission => permission.Id)
            .ValueGeneratedNever();

        builder.Property(permission => permission.Key)
            .HasMaxLength(80)
            .IsRequired();

        builder.Property(permission => permission.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(permission => permission.NormalizedName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(permission => permission.DeletedAtUtc)
            .IsRequired(false);

        builder.Property(permission => permission.DeletedByAccountId)
            .IsRequired(false);

        builder.HasIndex(permission => permission.Key)
            .IsUnique()
            .HasDatabaseName("UX_Permissions_Key");

        builder.HasQueryFilter(permission => permission.DeletedAtUtc == null);

        builder.HasData(new Permission
        {
            Id = ManageOwnPermissionId,
            Key = "Accounts.ManageOwn",
            Name = "Manage Own Account",
            NormalizedName = "MANAGE OWN ACCOUNT"
        });
    }
}