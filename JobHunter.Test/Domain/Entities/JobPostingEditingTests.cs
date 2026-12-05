
using JobHunter.Domain.Entities;
using JobHunter.Domain.Enums;
using Xunit;

namespace JobHunter.Test.Domain.Entities;

public sealed class JobPostingEditingTests
{
    [Fact]
    public void UpdateDetails_ValidData_UpdatesProperties()
    {
        var job = CreateJob();

        job.UpdateDetails(
            "  Backend Developer  ",
            "  Updated Company  ",
            "  Budaors  ",
            "Updated description",
            WorkArrangement.Remote);

        Assert.Equal("Backend Developer", job.Title);
        Assert.Equal("Updated Company", job.Company);
        Assert.Equal("Budaors", job.Location);
        Assert.Equal("Updated description", job.Description);

        Assert.Equal(
            WorkArrangement.Remote,
            job.WorkArrangement);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void UpdateDetails_EmptyTitle_Throws(
        string? title)
    {
        var job = CreateJob();

        Assert.Throws<ArgumentException>(() =>
            job.UpdateDetails(
                title!,
                "Updated Company",
                "Updated Location",
                "Updated description",
                WorkArrangement.Remote));

        Assert.Equal("Junior Developer", job.Title);

        Assert.Equal("Example Kft.", job.Company);
    }

    [Fact]
    public void UpdateDetails_MissingMetadata_StoresNull()
    {
        var job = CreateJob();

        job.UpdateDetails(
            "Developer",
            "   ",
            null,
            null!,
            WorkArrangement.Unknown);

        Assert.Null(job.Company);
        Assert.Null(job.Location);
        Assert.Equal(string.Empty, job.Description);
    }

    [Theory]
    [InlineData("title", 301)]
    [InlineData("company", 201)]
    [InlineData("location", 201)]
    public void UpdateDetails_TooLongField_ThrowsWithoutChanges(
        string field,
        int length)
    {
        var job = CreateJob();

        var title = "Updated title";
        var company = "Updated company";
        var location = "Updated location";

        switch (field)
        {
            case "title":
                title = new string('x', length);
                break;

            case "company":
                company = new string('x', length);
                break;

            case "location":
                location = new string('x', length);
                break;
        }

        Assert.Throws<ArgumentException>(() =>
            job.UpdateDetails(
                title,
                company,
                location,
                "Updated description",
                WorkArrangement.Remote));

        Assert.Equal("Junior Developer", job.Title);
        Assert.Equal("Example Kft.", job.Company);
        Assert.Equal("Budapest", job.Location);
        Assert.Equal("Description", job.Description);

        Assert.Equal(
            WorkArrangement.Hybrid,
            job.WorkArrangement);
    }

    [Fact]
    public void UpdateDetails_InvalidWorkArrangement_Throws()
    {
        var job = CreateJob();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            job.UpdateDetails(
                "Updated title",
                null,
                null,
                "Updated description",
                (WorkArrangement)999));

        Assert.Equal("Junior Developer", job.Title);

        Assert.Equal(
            WorkArrangement.Hybrid,
            job.WorkArrangement);
    }

    [Fact]
    public void UpdateDetails_PreservesIdentityAndTracking()
    {
        var job = CreateJob();

        var source = new JobPostingSource(
            JobSourceType.Jooble,
            "https://example.com/jobs/123",
            "123");

        job.AddSource(source);

        job.MarkAsViewed();
        job.SetSaved(true);
        job.SetIgnored(true);

        job.ChangeStatus(ApplicationStatus.Applied);

        job.Archive();

        var originalId = job.Id;

        var discoveredAt = job.DiscoveredAt;

        var firstViewedAt = job.FirstViewedAt;

        var lastViewedAt = job.LastViewedAt;

        var archivedAt = job.ArchivedAt;

        job.UpdateDetails(
            "Updated Developer",
            "Updated Company",
            "Updated Location",
            "Updated description",
            WorkArrangement.Remote);

        Assert.Equal(originalId, job.Id);

        Assert.Equal(discoveredAt, job.DiscoveredAt);

        Assert.Equal(firstViewedAt, job.FirstViewedAt);

        Assert.Equal(lastViewedAt, job.LastViewedAt);

        Assert.Equal(archivedAt, job.ArchivedAt);

        Assert.True(job.IsViewed);
        Assert.True(job.IsSaved);
        Assert.True(job.IsIgnored);
        Assert.True(job.IsArchived);

        Assert.Equal(
            ApplicationStatus.Applied,
            job.Status);

        Assert.Single(job.Sources);

        Assert.Contains(source, job.Sources);
    }

    private static JobPosting CreateJob()
    {
        return new JobPosting(
            "Junior Developer",
            "Example Kft.",
            "Budapest",
            "Description",
            WorkArrangement.Hybrid);
    }
}
