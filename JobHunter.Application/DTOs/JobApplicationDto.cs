
using JobHunter.Domain.Enums;

namespace JobHunter.Application.DTOs;

public sealed record JobApplicationDto(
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
