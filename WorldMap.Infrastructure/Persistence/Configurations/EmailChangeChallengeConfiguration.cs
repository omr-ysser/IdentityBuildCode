using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorldMap.Domain.Entities;

namespace WorldMap.Infrastructure.Persistence.Configurations;

public sealed class EmailChangeChallengeConfiguration
    : IEntityTypeConfiguration<EmailChangeChallenge>
{
    public void Configure(EntityTypeBuilder<EmailChangeChallenge> builder)
    {
        builder.ToTable("EmailChangeChallenges");

        builder.HasKey(challenge => challenge.AccountId);

        builder.Property(challenge => challenge.TargetEmail)
            .HasMaxLength(254)
            .IsRequired();

        builder.Property(challenge => challenge.Digest)
            .HasMaxLength(64)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(challenge => challenge.ExpiresAtUtc).IsRequired();

        builder.HasOne<Account>()
            .WithOne()
            .HasForeignKey<EmailChangeChallenge>(challenge => challenge.AccountId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
