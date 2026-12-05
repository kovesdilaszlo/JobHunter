using JobHunter.Presentation.Models;

namespace JobHunter.Test.Presentation.Services;

internal static class PresentationTestData
{
    public static readonly DateTimeOffset ReferenceDate =
        new(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);

    public static JobModel CreateJob(
        string title = "Junior Developer",
        string? company = "Example Kft.",
        string? location = "Budapest",
        string description = "C# and SQL development",
        bool saved = false,
        bool viewed = false,
        bool ignored = false,
        bool archived = false,
        WorkArrangement arrangement = WorkArrangement.Hybrid,
        JobSourceType sourceType = JobSourceType.Jooble,
        DateTimeOffset? discoveredAt = null,
        DateTimeOffset? lastViewedAt = null)
    {
        var id = Guid.NewGuid();

        var sources = new List<JobSourceModel>
        {
            new(
                Guid.NewGuid(),
                sourceType,
                $"https://example.com/jobs/{id}",
                id.ToString())
        };

        return new JobModel(
            Id: id,
            Title: title,
            Company: company,
            Location: location,
            Description: description,
            WorkArrangement: arrangement,
            Status: ApplicationStatus.New,
            DiscoveredAt: discoveredAt ?? ReferenceDate,
            IsArchived: archived,
            Sources: sources,
            IsViewed: viewed,
            FirstViewedAt: lastViewedAt,
            LastViewedAt: lastViewedAt,
            IsSaved: saved,
            IsIgnored: ignored);
    }

    public static JobApplicationModel CreateApplication(
        JobModel job,
        ApplicationStage stage = ApplicationStage.Applied,
        DateTimeOffset? appliedAt = null,
        DateTimeOffset? interviewDate = null,
        DateTimeOffset? updatedAt = null,
        string? nextAction = null,
        string? notes = null)
    {
        return new JobApplicationModel(
            Id: Guid.NewGuid(),
            JobPostingId: job.Id,
            Stage: stage,
            AppliedAt: appliedAt,
            ResponseReceivedAt: null,
            InterviewScheduledAt: interviewDate,
            InterviewCompletedAt: null,
            Notes: notes,
            NextAction: nextAction,
            ContactName: null,
            ContactEmail: null,
            LastUpdatedAt: updatedAt ?? ReferenceDate);
    }

    public static ApplicationListRow CreateRow(
        string title = "Junior Developer",
        string? company = "Example Kft.",
        ApplicationStage stage = ApplicationStage.Applied,
        bool saved = false,
        bool archived = false,
        bool ignored = false,
        DateTimeOffset? appliedAt = null,
        DateTimeOffset? interviewDate = null,
        DateTimeOffset? updatedAt = null,
        string? nextAction = null)
    {
        var job = CreateJob(
            title: title,
            company: company,
            saved: saved,
            archived: archived,
            ignored: ignored);

        var application = CreateApplication(
            job,
            stage,
            appliedAt,
            interviewDate,
            updatedAt,
            nextAction);

        return new ApplicationListRow(job, application);
    }
}