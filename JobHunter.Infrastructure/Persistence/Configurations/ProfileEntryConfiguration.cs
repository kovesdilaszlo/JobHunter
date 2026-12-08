using JobHunter.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobHunter.Infrastructure.Persistence.Configurations;

public sealed class ProfileEntryConfiguration : IEntityTypeConfiguration<ProfileEntry>
{
    public void Configure(EntityTypeBuilder<ProfileEntry> builder)
    {
        builder.ToTable("ProfileEntries");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Kind).HasConversion<int>();
        builder.Property(x => x.Title).HasMaxLength(250).IsRequired();
        builder.Property(x => x.Category).HasMaxLength(100);
        builder.Property(x => x.Organization).HasMaxLength(200);
        builder.Property(x => x.Level).HasMaxLength(40);
        builder.Property(x => x.Description).HasMaxLength(5000);
        builder.Property(x => x.Evidence).HasMaxLength(3000);
        builder.Property(x => x.Url).HasMaxLength(2048);
        builder.HasIndex(x => new { x.ProfessionalProfileId, x.Kind });
        // EvidenceEntryId is a logical intra-aggregate reference, validated atomically
        // by ProfessionalProfile; it is not an independent cascading relationship.
    }
}
