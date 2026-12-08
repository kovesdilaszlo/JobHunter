using JobHunter.Domain.Enums;

namespace JobHunter.Domain.Entities;

// A stable identifier allows skills to refer to experience or portfolio evidence.
public sealed record ProfileEntryData(
    Guid Id,
    ProfileEntryKind Kind,
    string Title,
    string? Category = null,
    string? Organization = null,
    string? Level = null,
    string? Description = null,
    string? Evidence = null,
    string? Url = null,
    DateOnly? StartDate = null,
    DateOnly? EndDate = null,
    Guid? EvidenceEntryId = null,
    bool IsVerified = false);
