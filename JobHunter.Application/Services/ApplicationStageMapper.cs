
using JobHunter.Domain.Enums;

namespace JobHunter.Application.Services;

public static class ApplicationStageMapper
{
    public static ApplicationStage FromLegacy(
        ApplicationStatus status)
    {
        return status switch
        {
            ApplicationStatus.New =>
                ApplicationStage.NotApplied,

            ApplicationStatus.Saved =>
                ApplicationStage.NotApplied,

            ApplicationStatus.Applied =>
                ApplicationStage.Applied,

            ApplicationStatus.Interview =>
                ApplicationStage.InterviewUnknown,

            ApplicationStatus.Rejected =>
                ApplicationStage.RejectedUnknown,

            ApplicationStatus.OfferReceived =>
                ApplicationStage.OfferReceived,

            _ => throw new ArgumentOutOfRangeException(
                nameof(status))
        };
    }

    public static ApplicationStatus ToLegacy(
        ApplicationStage stage)
    {
        return stage switch
        {
            ApplicationStage.NotApplied =>
                ApplicationStatus.New,

            ApplicationStage.Applied or
            ApplicationStage.ResponseReceived or
            ApplicationStage.Screening or
            ApplicationStage.NoResponse =>
                ApplicationStatus.Applied,

            ApplicationStage.InterviewScheduled or
            ApplicationStage.InterviewCompleted or
            ApplicationStage.TechnicalAssessment or
            ApplicationStage.InterviewUnknown =>
                ApplicationStatus.Interview,

            ApplicationStage.RejectedBeforeInterview or
            ApplicationStage.RejectedAfterInterview or
            ApplicationStage.RejectedUnknown or
            ApplicationStage.Withdrawn or
            ApplicationStage.OfferDeclined =>
                ApplicationStatus.Rejected,

            ApplicationStage.OfferReceived or
            ApplicationStage.OfferAccepted =>
                ApplicationStatus.OfferReceived,

            _ => throw new ArgumentOutOfRangeException(
                nameof(stage))
        };
    }
}
