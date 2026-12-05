namespace JobHunter.Presentation.Models;

public sealed record ApplicationListRow(
    JobModel Job,
    JobApplicationModel Application)
{
    public Guid Id => Application.Id;

    public Guid JobPostingId => Job.Id;

    public string Title => Job.Title;

    public string Company => Job.DisplayCompany;

    public bool IsSaved => Job.IsSaved;

    public ApplicationStage Stage => Application.Stage;

    public DateTimeOffset? AppliedAt =>
        Application.AppliedAt;

    public DateTimeOffset? InterviewDate =>
        Application.InterviewScheduledAt;

    public string? NextAction =>
        Application.NextAction;
}