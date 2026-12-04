
using JobHunter.Domain.Entities;
using JobHunter.Domain.Enums;
using Xunit;

namespace JobHunter.Test.Domain.Entities;

public sealed class JobPostingInteractionTests
{
    [Fact]
    public void Constructor_NewJob_HasDefaultInteractionState()
    {
        var job = CreateJob();

        Assert.False(job.IsViewed);
        Assert.False(job.IsSaved);
        Assert.False(job.IsIgnored);
        Assert.False(job.IsArchived);

        Assert.Null(job.FirstViewedAt);
        Assert.Null(job.LastViewedAt);
    }

    [Fact]
    public void MarkAsViewed_FirstView_SetsBothTimestamps()
    {
        var job = CreateJob();

        var before = DateTimeOffset.UtcNow;

        job.MarkAsViewed();

        var after = DateTimeOffset.UtcNow;

        Assert.True(job.IsViewed);

        Assert.NotNull(job.FirstViewedAt);
        Assert.NotNull(job.LastViewedAt);

        Assert.Equal(
            job.FirstViewedAt,
            job.LastViewedAt);

        Assert.InRange(
            job.FirstViewedAt.Value,
            before,
            after);
    }

    [Fact]
    public void MarkAsViewed_RepeatView_PreservesFirstViewedAt()
    {
        var job = CreateJob();

        job.MarkAsViewed();

        var firstViewedAt = job.FirstViewedAt;

        var previousLastViewedAt = job.LastViewedAt;

        job.MarkAsViewed();

        Assert.Equal(
            firstViewedAt,
            job.FirstViewedAt);

        Assert.NotNull(job.LastViewedAt);
        Assert.NotNull(previousLastViewedAt);

        Assert.True(
            job.LastViewedAt.Value >=
            previousLastViewedAt.Value);
    }

    [Fact]
    public void MarkAsUnread_PreviouslyViewed_PreservesTimestamps()
    {
        var job = CreateJob();

        job.MarkAsViewed();

        var firstViewedAt = job.FirstViewedAt;

        var lastViewedAt = job.LastViewedAt;

        job.MarkAsUnread();

        Assert.False(job.IsViewed);

        Assert.Equal(
            firstViewedAt,
            job.FirstViewedAt);

        Assert.Equal(
            lastViewedAt,
            job.LastViewedAt);
    }

    [Fact]
    public void MarkAsUnread_NewJob_DoesNotInventTimestamps()
    {
        var job = CreateJob();

        job.MarkAsUnread();

        Assert.False(job.IsViewed);

        Assert.Null(job.FirstViewedAt);
        Assert.Null(job.LastViewedAt);
    }

    [Fact]
    public void MarkAsViewed_AfterMarkingUnread_PreservesFirstView()
    {
        var job = CreateJob();

        job.MarkAsViewed();

        var firstViewedAt = job.FirstViewedAt;

        job.MarkAsUnread();

        job.MarkAsViewed();

        Assert.True(job.IsViewed);

        Assert.Equal(
            firstViewedAt,
            job.FirstViewedAt);
    }

    [Fact]
    public void SetSaved_True_SavesJob()
    {
        var job = CreateJob();

        job.SetSaved(true);

        Assert.True(job.IsSaved);

        Assert.False(job.IsViewed);
        Assert.False(job.IsIgnored);
        Assert.False(job.IsArchived);

        Assert.Equal(
            ApplicationStatus.New,
            job.Status);
    }

    [Fact]
    public void SetSaved_False_RemovesBookmark()
    {
        var job = CreateJob();

        job.SetSaved(true);

        job.SetSaved(false);

        Assert.False(job.IsSaved);
    }

    [Fact]
    public void SetIgnored_True_IgnoresJob()
    {
        var job = CreateJob();

        job.SetIgnored(true);

        Assert.True(job.IsIgnored);

        Assert.False(job.IsViewed);
        Assert.False(job.IsSaved);
        Assert.False(job.IsArchived);
    }

    [Fact]
    public void SetIgnored_False_RestoresIgnoredJob()
    {
        var job = CreateJob();

        job.SetIgnored(true);

        job.SetIgnored(false);

        Assert.False(job.IsIgnored);
    }

    [Fact]
    public void MarkAsViewed_DoesNotChangeApplicationStatus()
    {
        var job = CreateJob();

        job.ChangeStatus(ApplicationStatus.Applied);

        job.MarkAsViewed();

        Assert.True(job.IsViewed);

        Assert.Equal(
            ApplicationStatus.Applied,
            job.Status);
    }

    [Fact]
    public void InteractionFlags_CanExistIndependently()
    {
        var job = CreateJob();

        job.MarkAsViewed();

        job.SetSaved(true);

        job.SetIgnored(true);

        job.ChangeStatus(ApplicationStatus.Applied);

        job.Archive();

        Assert.True(job.IsViewed);
        Assert.True(job.IsSaved);
        Assert.True(job.IsIgnored);
        Assert.True(job.IsArchived);

        Assert.Equal(
            ApplicationStatus.Applied,
            job.Status);
    }

    [Fact]
    public void Restore_PreservesInteractionFlags()
    {
        var job = CreateJob();

        job.MarkAsViewed();

        job.SetSaved(true);

        job.SetIgnored(true);

        job.Archive();

        job.Restore();

        Assert.False(job.IsArchived);
        Assert.True(job.IsViewed);
        Assert.True(job.IsSaved);
        Assert.True(job.IsIgnored);
    }

    [Fact]
    public void ChangeStatus_LegacySaved_SetsBookmark()
    {
        var job = CreateJob();

        job.ChangeStatus(ApplicationStatus.Saved);

        Assert.True(job.IsSaved);

        Assert.Equal(
            ApplicationStatus.Saved,
            job.Status);
    }

    [Fact]
    public void ChangeStatus_Applied_PreservesBookmark()
    {
        var job = CreateJob();

        job.SetSaved(true);

        job.ChangeStatus(ApplicationStatus.Applied);

        Assert.True(job.IsSaved);

        Assert.Equal(
            ApplicationStatus.Applied,
            job.Status);
    }

    private static JobPosting CreateJob()
    {
        return new JobPosting(
            "Junior C# Developer",
            "Example Kft.",
            "Budapest",
            "Developer position",
            WorkArrangement.Hybrid);
    }
}
