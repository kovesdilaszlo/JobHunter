using JobHunter.Presentation.Models;
using JobHunter.Presentation.Services;
using Xunit;

namespace JobHunter.Test.Presentation.Services;

public sealed class DashboardServiceTests
{
    private readonly DashboardService _service = new();

    [Fact]
    public void Calculate_EmptyCollections_ReturnsZero()
    {
        var result = _service.Calculate(
            Array.Empty<JobModel>(),
            Array.Empty<JobApplicationModel>());

        Assert.Equal(0, result.TotalJobs);
        Assert.Equal(0, result.ActiveJobs);
        Assert.Equal(0, result.TrackedApplications);
        Assert.Equal(0, result.SubmittedApplications);

        Assert.Equal(0.0, result.RejectionRate);
        Assert.Equal(0.0, result.AcceptedOfferRate);
        Assert.Equal(0.0, result.ViewedPercentage);

        Assert.All(
            result.StageDistribution,
            x => Assert.Equal(0, x.Count));
    }

    [Fact]
    public void Calculate_ActiveJobs_ExcludesIgnoredAndArchived()
    {
        var jobs = new[]
        {
            PresentationTestData.CreateJob(viewed: true),
            PresentationTestData.CreateJob(viewed: false),
            PresentationTestData.CreateJob(archived: true),
            PresentationTestData.CreateJob(ignored: true)
        };

        var result = _service.Calculate(
            jobs,
            Array.Empty<JobApplicationModel>());

        Assert.Equal(4, result.TotalJobs);
        Assert.Equal(2, result.ActiveJobs);
        Assert.Equal(1, result.ViewedJobs);
        Assert.Equal(1, result.UnreadJobs);
        Assert.Equal(1, result.ArchivedJobs);
        Assert.Equal(1, result.IgnoredJobs);
        Assert.Equal(50.0, result.ViewedPercentage);
    }

    [Fact]
    public void Calculate_SavedJobs_IncludesArchivedBookmarks()
    {
        var jobs = new[]
        {
            PresentationTestData.CreateJob(saved: true),

            PresentationTestData.CreateJob(
                saved: true,
                archived: true),

            PresentationTestData.CreateJob(saved: false)
        };

        var result = _service.Calculate(
            jobs,
            Array.Empty<JobApplicationModel>());

        Assert.Equal(2, result.SavedJobs);
    }

    [Fact]
    public void Calculate_UsesActualApplicationStages()
    {
        var applied = PresentationTestData.CreateRow(
            stage: ApplicationStage.Applied);

        var interview = PresentationTestData.CreateRow(
            stage: ApplicationStage.InterviewScheduled);

        var rejected = PresentationTestData.CreateRow(
            stage: ApplicationStage.RejectedAfterInterview);

        var result = CalculateRows(
            applied,
            interview,
            rejected);

        Assert.Equal(3, result.TrackedApplications);
        Assert.Equal(3, result.SubmittedApplications);
        Assert.Equal(2, result.ActiveApplications);
        Assert.Equal(1, result.InterviewApplications);
        Assert.Equal(1, result.RejectedApplications);
    }

    [Fact]
    public void Calculate_NotApplied_IsNotSubmitted()
    {
        var notApplied = PresentationTestData.CreateRow(
            stage: ApplicationStage.NotApplied);

        var applied = PresentationTestData.CreateRow(
            stage: ApplicationStage.Applied);

        var result = CalculateRows(
            notApplied,
            applied);

        Assert.Equal(2, result.TrackedApplications);
        Assert.Equal(1, result.SubmittedApplications);
        Assert.Equal(1, result.ActiveApplications);
    }

    [Fact]
    public void Calculate_ArchivedJob_PreservesApplicationCount()
    {
        var row = PresentationTestData.CreateRow(
            stage: ApplicationStage.InterviewScheduled,
            archived: true);

        var result = CalculateRows(row);

        Assert.Equal(0, result.ActiveJobs);

        Assert.Equal(1, result.TrackedApplications);
        Assert.Equal(1, result.ActiveApplications);
        Assert.Equal(1, result.InterviewApplications);
    }

    [Fact]
    public void Calculate_RejectedStages_AreCountedTogether()
    {
        var rows = new[]
        {
            PresentationTestData.CreateRow(
                stage: ApplicationStage.RejectedBeforeInterview),

            PresentationTestData.CreateRow(
                stage: ApplicationStage.RejectedAfterInterview),

            PresentationTestData.CreateRow(
                stage: ApplicationStage.RejectedUnknown)
        };

        var result = CalculateRows(rows);

        Assert.Equal(3, result.RejectedApplications);
        Assert.Equal(100.0, result.RejectionRate);
        Assert.Equal(0, result.ActiveApplications);
    }

    [Fact]
    public void Calculate_Offers_AreCountedSeparately()
    {
        var rows = new[]
        {
            PresentationTestData.CreateRow(
                stage: ApplicationStage.OfferReceived),

            PresentationTestData.CreateRow(
                stage: ApplicationStage.OfferAccepted),

            PresentationTestData.CreateRow(
                stage: ApplicationStage.OfferDeclined)
        };

        var result = CalculateRows(rows);

        Assert.Equal(1, result.PendingOffers);
        Assert.Equal(1, result.AcceptedOffers);
        Assert.Equal(1, result.DeclinedOffers);
        Assert.Equal(1, result.ActiveApplications);
    }

    [Fact]
    public void Calculate_RejectionRate_UsesSubmittedApplications()
    {
        var rows = new[]
        {
            PresentationTestData.CreateRow(
                stage: ApplicationStage.NotApplied),

            PresentationTestData.CreateRow(
                stage: ApplicationStage.Applied),

            PresentationTestData.CreateRow(
                stage: ApplicationStage.RejectedAfterInterview)
        };

        var result = CalculateRows(rows);

        Assert.Equal(50.0, result.RejectionRate);
    }

    [Fact]
    public void Calculate_AcceptedOfferRate_UsesSubmittedApplications()
    {
        var rows = new[]
        {
            PresentationTestData.CreateRow(
                stage: ApplicationStage.OfferAccepted),

            PresentationTestData.CreateRow(
                stage: ApplicationStage.Applied)
        };

        var result = CalculateRows(rows);

        Assert.Equal(50.0, result.AcceptedOfferRate);
    }

    [Fact]
    public void Calculate_Distribution_ContainsEveryStage()
    {
        var rows = Enum.GetValues<ApplicationStage>()
            .Select(stage =>
                PresentationTestData.CreateRow(stage: stage))
            .ToArray();

        var result = CalculateRows(rows);

        Assert.Equal(
            Enum.GetValues<ApplicationStage>().Length,
            result.StageDistribution.Count);

        Assert.All(
            result.StageDistribution,
            item => Assert.Equal(1, item.Count));

        Assert.Equal(
            result.TrackedApplications,
            result.StageDistribution.Sum(x => x.Count));
    }

    [Fact]
    public void UpcomingInterviews_ExcludesPastDates()
    {
        var now = PresentationTestData.ReferenceDate;

        var past = PresentationTestData.CreateRow(
            stage: ApplicationStage.InterviewScheduled,
            interviewDate: now.AddDays(-1));

        var future = PresentationTestData.CreateRow(
            stage: ApplicationStage.InterviewScheduled,
            interviewDate: now.AddDays(1));

        var result = _service.GetUpcomingInterviews(
            new[] { past, future },
            now);

        Assert.Single(result);
        Assert.Equal(future.Id, result[0].Id);
    }

    [Fact]
    public void UpcomingInterviews_ExcludesRejectedApplications()
    {
        var now = PresentationTestData.ReferenceDate;

        var rejected = PresentationTestData.CreateRow(
            stage: ApplicationStage.RejectedAfterInterview,
            interviewDate: now.AddDays(1));

        var result = _service.GetUpcomingInterviews(
            new[] { rejected },
            now);

        Assert.Empty(result);
    }

    [Fact]
    public void UpcomingInterviews_OrdersByNearestDate()
    {
        var now = PresentationTestData.ReferenceDate;

        var later = PresentationTestData.CreateRow(
            stage: ApplicationStage.InterviewScheduled,
            interviewDate: now.AddDays(5));

        var earlier = PresentationTestData.CreateRow(
            stage: ApplicationStage.InterviewScheduled,
            interviewDate: now.AddDays(1));

        var result = _service.GetUpcomingInterviews(
            new[] { later, earlier },
            now);

        Assert.Equal(earlier.Id, result[0].Id);
        Assert.Equal(later.Id, result[1].Id);
    }

    [Fact]
    public void UpcomingInterviews_RespectsLimit()
    {
        var now = PresentationTestData.ReferenceDate;

        var rows = Enumerable.Range(1, 5)
            .Select(day =>
                PresentationTestData.CreateRow(
                    stage: ApplicationStage.InterviewScheduled,
                    interviewDate: now.AddDays(day)))
            .ToList();

        var result = _service.GetUpcomingInterviews(
            rows,
            now,
            count: 2);

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void RecentJobs_ExcludesArchivedAndIgnored()
    {
        var active = PresentationTestData.CreateJob();

        var archived = PresentationTestData.CreateJob(
            archived: true);

        var ignored = PresentationTestData.CreateJob(
            ignored: true);

        var result = _service.GetRecentJobs(
            new[] { active, archived, ignored });

        Assert.Single(result);
        Assert.Equal(active.Id, result[0].Id);
    }

    [Fact]
    public void RecentJobs_ReturnsNewestFirst()
    {
        var older = PresentationTestData.CreateJob(
            discoveredAt: PresentationTestData.ReferenceDate);

        var newer = PresentationTestData.CreateJob(
            discoveredAt:
                PresentationTestData.ReferenceDate.AddDays(1));

        var result = _service.GetRecentJobs(
            new[] { older, newer });

        Assert.Equal(newer.Id, result[0].Id);
        Assert.Equal(older.Id, result[1].Id);
    }

    [Fact]
    public void RecentJobs_RespectsLimit()
    {
        var jobs = Enumerable.Range(1, 5)
            .Select(_ => PresentationTestData.CreateJob())
            .ToList();

        var result = _service.GetRecentJobs(jobs, 2);

        Assert.Equal(2, result.Count);
    }

    private DashboardStatistics CalculateRows(
        params ApplicationListRow[] rows)
    {
        return _service.Calculate(
            rows.Select(x => x.Job),
            rows.Select(x => x.Application));
    }
}