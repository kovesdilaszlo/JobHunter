namespace JobHunter.Presentation.Models;

public sealed record ApplicationStageCount(
    ApplicationStage Stage,
    int Count);

public sealed record DashboardStatistics(
    int TotalJobs,
    int ActiveJobs,
    int UnreadJobs,
    int ViewedJobs,
    int SavedJobs,
    int IgnoredJobs,
    int ArchivedJobs,
    int TrackedApplications,
    int SubmittedApplications,
    int ActiveApplications,
    int InterviewApplications,
    int RejectedApplications,
    int PendingOffers,
    int AcceptedOffers,
    int DeclinedOffers,
    int WithdrawnApplications,
    int NoResponseApplications,
    IReadOnlyList<ApplicationStageCount> StageDistribution)
{
    public double RejectionRate =>
        SubmittedApplications == 0
            ? 0
            : RejectedApplications * 100.0
                / SubmittedApplications;

    public double AcceptedOfferRate =>
        SubmittedApplications == 0
            ? 0
            : AcceptedOffers * 100.0
                / SubmittedApplications;

    public double ViewedPercentage =>
        ActiveJobs == 0
            ? 0
            : ViewedJobs * 100.0 / ActiveJobs;
}