using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorldMap.Domain.Entities;

namespace WorldMap.Infrastructure.Persistence.Configurations;

public sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    internal static readonly Guid MemberRoleId =
        new("7ff12563-8c13-456b-9f91-b77d4ee43b81");

    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles", table =>
        {
            table.HasCheckConstraint(
                "CK_Roles_RequiredText",
                "LEN(LTRIM(RTRIM([Key]))) > 0 AND " +
                "LEN(LTRIM(RTRIM([Name]))) > 0 AND " +
                "LEN(LTRIM(RTRIM([NormalizedName]))) > 0");
        });

        builder.HasKey(role => role.Id);

        builder.Property(role => role.Id)
            .ValueGeneratedNever();

        builder.Property(role => role.Key)
            .HasMaxLength(80)
            .IsRequired();

        builder.Property(role => role.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(role => role.NormalizedName)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(role => role.Key)
            .IsUnique()
            .HasDatabaseName("UX_Roles_Key");

        builder.HasIndex(role => role.NormalizedName)
            .IsUnique()
            .HasDatabaseName("UX_Roles_NormalizedName");

        builder.HasQueryFilter(role => role.DeletedAtUtc == null);

        builder.HasData(new Role
        {
            Id = MemberRoleId,
            Key = "Member",
            Name = "Member",
            NormalizedName = "MEMBER"
        });
    }
}