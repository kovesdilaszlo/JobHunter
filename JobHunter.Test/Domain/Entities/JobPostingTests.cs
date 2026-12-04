
using JobHunter.Domain.Entities;
using JobHunter.Domain.Enums;
using Xunit;

namespace JobHunter.Test.Domain.Entities;

public sealed class JobPostingTests
{
    // Constructor tests

    [Fact]
    public void Constructor_ValidData_CreatesJobPosting()
    {
        var job = new JobPosting(
            "Junior C# Developer",
            "Example Kft.",
            "Budapest",
            "Developer position",
            WorkArrangement.Hybrid);

        Assert.NotEqual(Guid.Empty, job.Id);

        Assert.Equal(
            "Junior C# Developer",
            job.Title);

        Assert.Equal("Example Kft.", job.Company);
        Assert.Equal("Budapest", job.Location);
        Assert.Equal("Developer position", job.Description);

        Assert.Equal(
            WorkArrangement.Hybrid,
            job.WorkArrangement);

        Assert.Equal(
            ApplicationStatus.New,
            job.Status);

        Assert.False(job.IsArchived);
        Assert.Null(job.ArchivedAt);
        Assert.Null(job.PublishedAt);
        Assert.Empty(job.Sources);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyTitle_ThrowsArgumentException(
        string? title)
    {
        Assert.Throws<ArgumentException>(() =>
            new JobPosting(
                title!,
                "Example Kft.",
                "Budapest",
                "Description",
                WorkArrangement.Hybrid));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyCompany_StoresNull(
        string? company)
    {
        var job = new JobPosting(
            "Junior Developer",
            company,
            "Budapest",
            "Description",
            WorkArrangement.Hybrid);

        Assert.Null(job.Company);
        Assert.Equal("Junior Developer", job.Title);
        Assert.Equal("Budapest", job.Location);
    }

    [Fact]
    public void Constructor_EmptyLocation_StoresNull()
    {
        var job = new JobPosting(
            "Junior Developer",
            "Example Kft.",
            string.Empty,
            "Description",
            WorkArrangement.Hybrid);

        Assert.Null(job.Location);
        Assert.Equal("Example Kft.", job.Company);
    }

    [Fact]
    public void Constructor_NullDescription_UsesEmptyString()
    {
        var job = new JobPosting(
            "Junior Developer",
            "Example Kft.",
            "Budapest",
            null!,
            WorkArrangement.Hybrid);

        Assert.Equal(string.Empty, job.Description);
    }

    [Fact]
    public void Constructor_WhitespaceValues_TrimsProperties()
    {
        var job = new JobPosting(
            "  Junior Developer  ",
            "  Example Kft.  ",
            "  Budapest  ",
            "Description",
            WorkArrangement.Hybrid);

        Assert.Equal("Junior Developer", job.Title);
        Assert.Equal("Example Kft.", job.Company);
        Assert.Equal("Budapest", job.Location);
    }

    [Fact]
    public void Constructor_InvalidWorkArrangement_ThrowsException()
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            new JobPosting(
                "Junior Developer",
                "Example Kft.",
                "Budapest",
                "Description",
                (WorkArrangement)999));
    }

    [Fact]
    public void Constructor_ValidData_SetsDiscoveryTime()
    {
        var before = DateTimeOffset.UtcNow;

        var job = CreateJobPosting();

        var after = DateTimeOffset.UtcNow;

        Assert.InRange(
            job.DiscoveredAt,
            before,
            after);
    }

    // Application status tests

    [Fact]
    public void ChangeStatus_ValidStatus_UpdatesStatus()
    {
        var job = CreateJobPosting();

        job.ChangeStatus(ApplicationStatus.Applied);

        Assert.Equal(
            ApplicationStatus.Applied,
            job.Status);
    }

    [Fact]
    public void ChangeStatus_InvalidStatus_ThrowsException()
    {
        var job = CreateJobPosting();

        Assert.ThrowsAny<ArgumentException>(() =>
            job.ChangeStatus(
                (ApplicationStatus)999));

        Assert.Equal(
            ApplicationStatus.New,
            job.Status);
    }

    // Archive and restore tests

    [Fact]
    public void Archive_ActiveJob_ArchivesJob()
    {
        var job = CreateJobPosting();

        var before = DateTimeOffset.UtcNow;

        job.Archive();

        var after = DateTimeOffset.UtcNow;

        Assert.True(job.IsArchived);
        Assert.NotNull(job.ArchivedAt);

        Assert.InRange(
            job.ArchivedAt.Value,
            before,
            after);
    }

    [Fact]
    public void Archive_AlreadyArchived_DoesNotChangeTimestamp()
    {
        var job = CreateJobPosting();

        job.Archive();

        var originalArchivedAt = job.ArchivedAt;

        job.Archive();

        Assert.True(job.IsArchived);

        Assert.Equal(
            originalArchivedAt,
            job.ArchivedAt);
    }

    [Fact]
    public void Restore_ArchivedJob_RestoresJob()
    {
        var job = CreateJobPosting();

        job.Archive();

        job.Restore();

        Assert.False(job.IsArchived);
        Assert.Null(job.ArchivedAt);
    }

    // Source management tests

    [Fact]
    public void AddSource_ValidSource_AddsSource()
    {
        var job = CreateJobPosting();

        var source = new JobPostingSource(
            JobSourceType.Jooble,
            "https://example.com/jobs/123",
            "123");

        job.AddSource(source);

        Assert.Single(job.Sources);

        Assert.Contains(
            source,
            job.Sources);

        Assert.Equal(
            job.Id,
            source.JobPostingId);
    }

    [Fact]
    public void AddSource_NullSource_ThrowsArgumentNullException()
    {
        var job = CreateJobPosting();

        Assert.Throws<ArgumentNullException>(() =>
            job.AddSource(null!));
    }

    [Fact]
    public void AddSource_DuplicateSource_ThrowsException()
    {
        var job = CreateJobPosting();

        var firstSource = new JobPostingSource(
            JobSourceType.Jooble,
            "https://example.com/jobs/123",
            "123");

        var duplicateSource = new JobPostingSource(
            JobSourceType.Jooble,
            "https://example.com/jobs/123",
            "123");

        job.AddSource(firstSource);

        Assert.Throws<InvalidOperationException>(() =>
            job.AddSource(duplicateSource));

        Assert.Single(job.Sources);
    }

    [Fact]
    public void AddSource_DifferentProviders_AllowsBoth()
    {
        var job = CreateJobPosting();

        var joobleSource = new JobPostingSource(
            JobSourceType.Jooble,
            "https://example.com/jobs/123",
            "123");

        var linkedInSource = new JobPostingSource(
            JobSourceType.LinkedIn,
            "https://example.com/jobs/123",
            "123");

        job.AddSource(joobleSource);
        job.AddSource(linkedInSource);

        Assert.Equal(2, job.Sources.Count);

        Assert.Contains(joobleSource, job.Sources);
        Assert.Contains(linkedInSource, job.Sources);
    }

    [Fact]
    public void AddSource_SameSourceDifferentJob_ThrowsException()
    {
        var firstJob = CreateJobPosting();
        var secondJob = CreateJobPosting();

        var source = new JobPostingSource(
            JobSourceType.Jooble,
            "https://example.com/jobs/123",
            "123");

        firstJob.AddSource(source);

        Assert.Throws<InvalidOperationException>(() =>
            secondJob.AddSource(source));

        Assert.Single(firstJob.Sources);
        Assert.Empty(secondJob.Sources);

        Assert.Equal(
            firstJob.Id,
            source.JobPostingId);
    }

    // Helper methods

    private static JobPosting CreateJobPosting()
    {
        return new JobPosting(
            "Junior C# Developer",
            "Example Kft.",
            "Budapest",
            "Developer position",
            WorkArrangement.Hybrid);
    }
}
