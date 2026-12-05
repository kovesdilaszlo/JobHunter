using JobHunter.Presentation.Models;

namespace JobHunter.Presentation.Services;

public sealed class DashboardService
{
    public DashboardStatistics Calculate(
        IEnumerable<JobModel> jobs,
        IEnumerable<JobApplicationModel> applications)
    {
        ArgumentNullException.ThrowIfNull(jobs);
        ArgumentNullException.ThrowIfNull(applications);

        var jobList = jobs.ToList();
        var applicationList = applications.ToList();

        var activeJobs = jobList
            .Where(x => !x.IsArchived && !x.IsIgnored)
            .ToList();

        var distribution = Enum
            .GetValues<ApplicationStage>()
            .Select(stage =>
                new ApplicationStageCount(
                    stage,
                    applicationList.Count(
                        x => x.Stage == stage)))
            .ToList();

        return new DashboardStatistics(

            TotalJobs: jobList.Count,

            ActiveJobs: activeJobs.Count,

            UnreadJobs: activeJobs.Count(
                x => !x.IsViewed),

            ViewedJobs: activeJobs.Count(
                x => x.IsViewed),

            SavedJobs: jobList.Count(
                x => x.IsSaved),

            IgnoredJobs: jobList.Count(
                x => x.IsIgnored),

            ArchivedJobs: jobList.Count(
                x => x.IsArchived),

            TrackedApplications: applicationList.Count,

            SubmittedApplications: applicationList.Count(
                x => x.Stage != ApplicationStage.NotApplied),

            ActiveApplications: applicationList.Count(
                x => IsActive(x.Stage)),

            InterviewApplications: applicationList.Count(
                x => IsInterview(x.Stage)),

            RejectedApplications: applicationList.Count(
                x => IsRejected(x.Stage)),

            PendingOffers: applicationList.Count(
                x => x.Stage ==
                    ApplicationStage.OfferReceived),

            AcceptedOffers: applicationList.Count(
                x => x.Stage ==
                    ApplicationStage.OfferAccepted),

            DeclinedOffers: applicationList.Count(
                x => x.Stage ==
                    ApplicationStage.OfferDeclined),

            WithdrawnApplications: applicationList.Count(
                x => x.Stage ==
                    ApplicationStage.Withdrawn),

            NoResponseApplications: applicationList.Count(
                x => x.Stage ==
                    ApplicationStage.NoResponse),

            StageDistribution: distribution);
    }

    public IReadOnlyList<ApplicationListRow>
        GetUpcomingInterviews(
            IEnumerable<ApplicationListRow> rows,
            DateTimeOffset now,
            int count = 10)
    {
        ArgumentNullException.ThrowIfNull(rows);

        if (count < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(count));
        }

        return rows
            .Where(x =>
                x.Stage == ApplicationStage.InterviewScheduled &&
                x.InterviewDate.HasValue &&
                x.InterviewDate.Value >= now)
            .OrderBy(x => x.InterviewDate)
            .ThenBy(x => x.Id)
            .Take(count)
            .ToList();
    }

    public IReadOnlyList<JobModel> GetRecentJobs(
        IEnumerable<JobModel> jobs,
        int count = 10)
    {
        ArgumentNullException.ThrowIfNull(jobs);

        if (count < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(count));
        }

        return jobs
            .Where(x => !x.IsArchived && !x.IsIgnored)
            .OrderByDescending(x => x.DiscoveredAt)
            .ThenBy(x => x.Id)
            .Take(count)
            .ToList();
    }

    public static bool IsInterview(ApplicationStage stage)
    {
        return stage is
            ApplicationStage.InterviewScheduled or
            ApplicationStage.InterviewCompleted or
            ApplicationStage.TechnicalAssessment or
            ApplicationStage.InterviewUnknown;
    }

    public static bool IsRejected(ApplicationStage stage)
    {
        return stage is
            ApplicationStage.RejectedBeforeInterview or
            ApplicationStage.RejectedAfterInterview or
            ApplicationStage.RejectedUnknown;
    }

    public static bool IsActive(ApplicationStage stage)
    {
        return stage is
            ApplicationStage.Applied or
            ApplicationStage.NoResponse or
            ApplicationStage.ResponseReceived or
            ApplicationStage.Screening or
            ApplicationStage.OfferReceived
            || IsInterview(stage);
    }
}