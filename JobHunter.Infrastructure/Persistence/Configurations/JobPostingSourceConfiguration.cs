using JobHunter.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobHunter.Infrastructure.Persistence.Configurations;

public sealed class JobPostingSourceConfiguration
    : IEntityTypeConfiguration<JobPostingSource>
{
    public void Configure(
        EntityTypeBuilder<JobPostingSource> builder)
    {
        builder.ToTable("JobPostingSources");

        // Primary key

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        // Properties

        builder.Property(x => x.SourceType)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.OriginalUrl)
            .HasMaxLength(2048)
            .IsRequired();

        builder.Property(x => x.NormalizedUrl)
            .HasMaxLength(2048)
            .IsRequired();

        builder.Property(x => x.UrlFingerprint)
            .HasMaxLength(64)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.ExternalId)
            .HasMaxLength(450);

        builder.Property(x => x.DiscoveredAt)
            .IsRequired();

        builder.Property(x => x.LastSeenAt);

        builder.Property(x => x.JobPostingId)
            .IsRequired();

        // Indexes

        builder.HasIndex(x => x.JobPostingId);

        builder.HasIndex(x => new
        {
            x.SourceType,
            x.ExternalId
        })
        .IsUnique()
        .HasFilter("[ExternalId] IS NOT NULL");

        builder.HasIndex(x => new
        {
            x.SourceType,
            x.UrlFingerprint
        })
        .IsUnique();

        builder.HasIndex(x => x.UrlFingerprint);
    }
}