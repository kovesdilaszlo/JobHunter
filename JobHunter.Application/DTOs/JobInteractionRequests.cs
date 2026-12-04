namespace JobHunter.Application.DTOs;

public sealed record UpdateJobViewedRequest(
    bool IsViewed);

public sealed record UpdateJobSavedRequest(
    bool IsSaved);

public sealed record UpdateJobIgnoredRequest(
    bool IsIgnored);
