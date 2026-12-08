using JobHunter.Domain.Entities;

namespace JobHunter.Application.DTOs;

public sealed record SaveProfessionalProfileRequest(
    Guid? Version,
    ProfileIdentity Identity,
    IReadOnlyList<ProfileEntryData> Entries);

public sealed record ProfessionalProfileDto(
    Guid Version,
    ProfileIdentity Identity,
    IReadOnlyList<ProfileEntryData> Entries,
    DateTimeOffset UpdatedAt);
