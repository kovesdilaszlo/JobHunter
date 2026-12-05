
using JobHunter.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobHunter.Infrastructure.Persistence.Configurations;

public sealed class JobApplicationConfiguration
    : IEntityTypeConfiguration<JobApplication>
{
    public void Configure(
        EntityTypeBuilder<JobApplication> builder)
    {
        builder.ToTable("JobApplications");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.Stage)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.AppliedAt)
            .IsRequired(false);

        builder.Property(x => x.ResponseReceivedAt)
            .IsRequired(false);

        builder.Property(x => x.InterviewScheduledAt)
            .IsRequired(false);

        builder.Property(x => x.InterviewCompletedAt)
            .IsRequired(false);

        builder.Property(x => x.Notes)
            .IsRequired(false);

        builder.Property(x => x.NextAction)
            .HasMaxLength(1000)
            .IsRequired(false);

        builder.Property(x => x.ContactName)
            .HasMaxLength(200)
            .IsRequired(false);

        builder.Property(x => x.ContactEmail)
            .HasMaxLength(320)
            .IsRequired(false);

        builder.Property(x => x.LastUpdatedAt)
            .IsRequired();

        builder.HasOne<JobPosting>()
            .WithOne()
            .HasForeignKey<JobApplication>(
                x => x.JobPostingId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.JobPostingId)
            .IsUnique();

        builder.HasIndex(x => x.Stage);
    }
}
