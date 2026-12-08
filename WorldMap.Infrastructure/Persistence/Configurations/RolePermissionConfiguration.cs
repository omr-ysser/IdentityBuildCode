using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorldMap.Domain.Entities;

namespace WorldMap.Infrastructure.Persistence.Configurations;

public sealed class RolePermissionConfiguration
    : IEntityTypeConfiguration<RolePermission>
{
    public void Configure(EntityTypeBuilder<RolePermission> builder)
    {
        builder.ToTable("RolePermissions");

        builder.HasKey(link => new { link.RoleId, link.PermissionId });

        builder.HasOne<Role>()
            .WithMany()
            .HasForeignKey(link => link.RoleId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Permission>()
            .WithMany()
            .HasForeignKey(link => link.PermissionId)
            .IsRequired()
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(link => link.PermissionId)
            .HasDatabaseName("IX_RolePermissions_PermissionId");

        builder.HasQueryFilter(link => link.DeletedAtUtc == null);

        builder.HasData(new
        {
            RoleId = RoleConfiguration.MemberRoleId,
            PermissionId = PermissionConfiguration.ManageOwnPermissionId,
            CreatedAtUtc = DateTimeOffset.UnixEpoch
        });
    }
}