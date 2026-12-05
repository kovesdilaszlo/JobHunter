
namespace JobHunter.Domain.Enums;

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

    // Migration compatibility.
    RejectedUnknown = 14,
    InterviewUnknown = 15
}
