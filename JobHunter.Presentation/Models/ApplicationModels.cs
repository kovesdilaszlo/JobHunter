
namespace JobHunter.Presentation.Models;

public enum ApplicationStage
{
    NotApplied = 0,
    Applied = 1,
    ResponseReceived = 2,
    Screening = 3,
    InterviewScheduled = 4,
    InterviewCompleted = 5,
    TechnicalAssessment = 6,
    RejectedBeforeInterview = 7,
    RejectedAfterInterview = 8,
    OfferReceived = 9,
    OfferAccepted = 10,
    OfferDeclined = 11,
    Withdrawn = 12,
    NoResponse = 13,
    RejectedUnknown = 14,
    InterviewUnknown = 15
}

public sealed record JobApplicationModel(
    Guid Id,
    Guid JobPostingId,
    ApplicationStage Stage,
    DateTimeOffset? AppliedAt,
    DateTimeOffset? ResponseReceivedAt,
    DateTimeOffset? InterviewScheduledAt,
    DateTimeOffset? InterviewCompletedAt,
    string? Notes,
    string? NextAction,
    string? ContactName,
    string? ContactEmail,
    DateTimeOffset LastUpdatedAt);

public sealed record ApplicationStatusHistoryModel(
    Guid Id,
    Guid ApplicationId,
    ApplicationStage? FromStage,
    ApplicationStage ToStage,
    DateTimeOffset ChangedAt,
    DateTimeOffset? EventAt,
    string? Note);

public sealed record CreateJobApplicationModel(
    Guid JobPostingId,
    ApplicationStage Stage = ApplicationStage.NotApplied,
    DateTimeOffset? EventAt = null,
    string? Notes = null);

public sealed record UpdateApplicationStageModel(
    ApplicationStage Stage,
    DateTimeOffset? EventAt = null,
    string? Note = null);

public sealed record UpdateApplicationDetailsModel(
    string? Notes,
    string? NextAction,
    string? ContactName,
    string? ContactEmail);

public sealed record UpdateApplicationDatesModel(
    DateTimeOffset? AppliedAt,
    DateTimeOffset? ResponseReceivedAt,
    DateTimeOffset? InterviewScheduledAt,
    DateTimeOffset? InterviewCompletedAt);

public static class ApplicationStageDisplay
{
    public static string GetLabel(ApplicationStage stage)
    {
        return stage switch
        {
            ApplicationStage.NotApplied => "Not applied",
            ApplicationStage.Applied => "Applied",
            ApplicationStage.ResponseReceived => "Response received",
            ApplicationStage.Screening => "Screening",
            ApplicationStage.InterviewScheduled => "Interview scheduled",
            ApplicationStage.InterviewCompleted => "Interview completed",
            ApplicationStage.TechnicalAssessment => "Technical assessment",
            ApplicationStage.RejectedBeforeInterview => "Rejected before interview",
            ApplicationStage.RejectedAfterInterview => "Rejected after interview",
            ApplicationStage.OfferReceived => "Offer received",
            ApplicationStage.OfferAccepted => "Offer accepted",
            ApplicationStage.OfferDeclined => "Offer declined",
            ApplicationStage.Withdrawn => "Withdrawn",
            ApplicationStage.NoResponse => "No response",
            ApplicationStage.RejectedUnknown => "Rejected (unspecified)",
            ApplicationStage.InterviewUnknown => "Interview (unspecified)",
            _ => "Unknown"
        };
    }

    public static string GetCssClass(ApplicationStage stage)
    {
        return stage switch
        {
            ApplicationStage.OfferReceived or
            ApplicationStage.OfferAccepted =>
                "status-completed",

            ApplicationStage.RejectedBeforeInterview or
            ApplicationStage.RejectedAfterInterview or
            ApplicationStage.RejectedUnknown =>
                "status-rejected",

            ApplicationStage.InterviewScheduled or
            ApplicationStage.InterviewCompleted or
            ApplicationStage.TechnicalAssessment or
            ApplicationStage.InterviewUnknown =>
                "status-interview",

            ApplicationStage.Applied or
            ApplicationStage.ResponseReceived or
            ApplicationStage.Screening =>
                "status-applied",

            _ => "status-pending"
        };
    }
}
