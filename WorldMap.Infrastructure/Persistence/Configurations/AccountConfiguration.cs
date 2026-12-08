using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorldMap.Domain.Entities;

namespace WorldMap.Infrastructure.Persistence.Configurations;

public sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts", table =>
        {
            table.HasCheckConstraint(
                "CK_Accounts_Email_NotBlank",
                "LEN(LTRIM(RTRIM([Email]))) > 0");

            table.HasCheckConstraint(
                "CK_Accounts_NormalizedEmail_NotBlank",
                "LEN(LTRIM(RTRIM([NormalizedEmail]))) > 0");

            table.HasCheckConstraint(
                "CK_Accounts_PasswordHash_NotBlank",
                "LEN(LTRIM(RTRIM([PasswordHash]))) > 0");

            table.HasCheckConstraint(
                "CK_Accounts_AuditDates",
                "[UpdatedAtUtc] IS NULL OR [UpdatedAtUtc] >= [CreatedAtUtc]");

            table.HasCheckConstraint(
                "CK_Accounts_UpdatedByRequiresUpdatedAt",
                "[UpdatedByAccountId] IS NULL OR [UpdatedAtUtc] IS NOT NULL");
        });

        builder.HasKey(account => account.Id);

        builder.Property(account => account.Id)
            .ValueGeneratedNever();

        builder.Property(account => account.FullName)
            .HasMaxLength(150)
            .IsRequired(false);

        builder.Property(account => account.Email)
            .HasMaxLength(254)
            .IsRequired();

        builder.Property(account => account.NormalizedEmail)
            .HasMaxLength(254)
            .UseCollation("Latin1_General_100_BIN2")
            .IsRequired();

        builder.HasIndex(account => account.NormalizedEmail)
            .IsUnique()
            .HasDatabaseName("UX_Accounts_NormalizedEmail");

        builder.Property(account => account.PasswordHash)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(account => account.Enabled)
            .IsRequired();

        builder.Property(account => account.Verified)
            .IsRequired();

        builder.Property(account => account.SecurityVersion)
            .IsRequired();

        builder.Property(account => account.CreatedAtUtc)
            .HasPrecision(7)
            .IsRequired();

        builder.Property(account => account.CreatedByAccountId)
            .IsRequired(false);

        builder.Property(account => account.UpdatedAtUtc)
            .HasPrecision(7)
            .IsRequired(false);

        builder.Property(account => account.UpdatedByAccountId)
            .IsRequired(false);

        builder.Property(account => account.DeletedAtUtc)
            .IsRequired(false);

        builder.Property(account => account.DeletedByAccountId)
            .IsRequired(false);

        builder.HasQueryFilter(account => account.DeletedAtUtc == null);
    }
}