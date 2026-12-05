
using JobHunter.Domain.Enums;

namespace JobHunter.Application.DTOs;

public sealed record ApplicationStatusHistoryDto(
    Guid Id,
    Guid ApplicationId,
    ApplicationStage? FromStage,
    ApplicationStage ToStage,
    DateTimeOffset ChangedAt,
    DateTimeOffset? EventAt,
    string? Note);
