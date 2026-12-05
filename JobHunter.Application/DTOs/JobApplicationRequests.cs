
using JobHunter.Domain.Enums;

namespace JobHunter.Application.DTOs;

public sealed record CreateJobApplicationRequest(
    Guid JobPostingId,
    ApplicationStage Stage = ApplicationStage.NotApplied,
    DateTimeOffset? EventAt = null,
    string? Notes = null);

public sealed record UpdateApplicationStageRequest(
    ApplicationStage Stage,
    DateTimeOffset? EventAt = null,
    string? Note = null);

public sealed record UpdateApplicationDetailsRequest(
    string? Notes,
    string? NextAction,
    string? ContactName,
    string? ContactEmail);

public sealed record UpdateApplicationDatesRequest(
    DateTimeOffset? AppliedAt,
    DateTimeOffset? ResponseReceivedAt,
    DateTimeOffset? InterviewScheduledAt,
    DateTimeOffset? InterviewCompletedAt);
