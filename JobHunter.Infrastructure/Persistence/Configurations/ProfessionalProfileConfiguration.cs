using JobHunter.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobHunter.Infrastructure.Persistence.Configurations;

public sealed class ProfessionalProfileConfiguration : IEntityTypeConfiguration<ProfessionalProfile>
{
    public void Configure(EntityTypeBuilder<ProfessionalProfile> builder)
    {
        builder.ToTable("ProfessionalProfiles", table =>
            table.HasCheckConstraint("CK_ProfessionalProfiles_Singleton", "[Id] = 1"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Version).IsConcurrencyToken();
        builder.Property(x => x.FullName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(320);
        builder.Property(x => x.Phone).HasMaxLength(80);
        builder.Property(x => x.Location).HasMaxLength(200);
        builder.Property(x => x.Headline).HasMaxLength(250);
        builder.Property(x => x.Summary).HasMaxLength(5000);
        builder.Property(x => x.PortfolioUrl).HasMaxLength(2048);
        builder.Property(x => x.LinkedInUrl).HasMaxLength(2048);
        builder.HasMany(x => x.Entries).WithOne()
            .HasForeignKey(x => x.ProfessionalProfileId).OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(x => x.Entries).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
