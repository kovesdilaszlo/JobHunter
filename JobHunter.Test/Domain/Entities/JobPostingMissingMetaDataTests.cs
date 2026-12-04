
using JobHunter.Domain.Entities;
using JobHunter.Domain.Enums;
using Xunit;

namespace JobHunter.Test.Domain.Entities;

public sealed class JobPostingMissingMetadataTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_MissingCompany_StoresNull(
        string? company)
    {
        var job = new JobPosting(
            "Junior Developer",
            company,
            "Budapest",
            "Developer position",
            WorkArrangement.Hybrid);

        Assert.Null(job.Company);

        Assert.Equal(
            "Budapest",
            job.Location);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_MissingLocation_StoresNull(
        string? location)
    {
        var job = new JobPosting(
            "Junior Developer",
            "Example Kft.",
            location,
            "Developer position",
            WorkArrangement.Unknown);

        Assert.Null(job.Location);

        Assert.Equal(
            "Example Kft.",
            job.Company);
    }

    [Fact]
    public void Constructor_MissingCompanyAndLocation_IsValid()
    {
        var job = new JobPosting(
            "Junior Developer",
            null,
            null,
            string.Empty,
            WorkArrangement.Unknown);

        Assert.Null(job.Company);

        Assert.Null(job.Location);

        Assert.Equal(
            "Junior Developer",
            job.Title);

        Assert.Equal(
            ApplicationStatus.New,
            job.Status);
    }

    [Fact]
    public void Constructor_ValidMetadata_TrimsValues()
    {
        var job = new JobPosting(
            "Junior Developer",
            "  Example Kft.  ",
            "  Budapest  ",
            "Description",
            WorkArrangement.Hybrid);

        Assert.Equal(
            "Example Kft.",
            job.Company);

        Assert.Equal(
            "Budapest",
            job.Location);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_MissingTitle_RemainsInvalid(
        string title)
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            new JobPosting(
                title,
                null,
                null,
                string.Empty,
                WorkArrangement.Unknown));
    }
}
