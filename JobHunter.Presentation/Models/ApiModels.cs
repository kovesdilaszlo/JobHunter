using static JobHunter.Presentation.Localization.UiText;
namespace JobHunter.Presentation.Models;

public enum ApplicationStatus
{
    New = 0,
    Saved = 1,
    Applied = 2,
    Interview = 3,
    Rejected = 4,
    OfferReceived = 5
}

public enum WorkArrangement
{
    Unknown = 0,
    OnSite = 1,
    Hybrid = 2,
    Remote = 3
}

public enum JobSourceType
{
    Manual = 0,
    Jooble = 1,
    LinkedIn = 2,
    NoFluffJobs = 3
}

public enum SearchExecutionStatus
{
    Pending = 0,
    Running = 1,
    Completed = 2,
    Failed = 3,
    PartiallyCompleted = 4,
    Cancelled = 5
}

public enum SearchTriggerType
{
    Manual = 0,
    Startup = 1,
    Scheduled = 2
}

public sealed record JobSourceModel(
    Guid Id,
    JobSourceType SourceType,
    string OriginalUrl,
    string? ExternalId);

public sealed record JobModel(
    Guid Id,
    string Title,
    string? Company,
    string? Location,
    string Description,
    WorkArrangement WorkArrangement,
    ApplicationStatus Status,
    DateTimeOffset DiscoveredAt,
    bool IsArchived,
    IReadOnlyList<JobSourceModel> Sources,
    bool IsViewed = false,
    DateTimeOffset? FirstViewedAt = null,
    DateTimeOffset? LastViewedAt = null,
    bool IsSaved = false,
    bool IsIgnored = false)
{
    public string DisplayCompany =>
        string.IsNullOrWhiteSpace(Company)
            ? L("Unknown company")
            : Company;

    public string DisplayLocation =>
        string.IsNullOrWhiteSpace(Location)
            ? L("Unknown location")
            : Location;

    public ApplicationStatus DisplayStatus =>
        Status == ApplicationStatus.Saved
            ? ApplicationStatus.New
            : Status;
}

public sealed record SearchProfileModel(
    Guid Id,
    string Name,
    string Keywords,
    string? Location,
    bool IncludeRemote,
    bool IsEnabled,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record SearchExecutionModel(
    Guid Id,
    Guid JobSearchProfileId,
    string ProviderName,
    SearchTriggerType TriggerType,
    SearchExecutionStatus Status,
    DateTimeOffset StartedAt,
    DateTimeOffset? CompletedAt,
    int RetrievedCount,
    int InsertedCount,
    int DuplicateCount,
    string? ErrorMessage)
{
    public TimeSpan? Duration =>
        CompletedAt.HasValue
            ? CompletedAt.Value - StartedAt
            : null;
}

public sealed record ApiQuotaModel(
    JobSourceType SourceType,
    DateOnly UsageDate,
    int DailyLimit,
    int RequestCount,
    DateTimeOffset? LastRequestAt)
{
    public int RemainingCount =>
        Math.Max(
            0,
            DailyLimit - RequestCount);

    public bool IsExhausted =>
        RemainingCount == 0;

    public double UsagePercentage =>
        DailyLimit > 0
            ? RequestCount * 100.0 / DailyLimit
            : 0;

    public DateTimeOffset ResetsAt =>
        new(
            UsageDate.AddDays(1)
                .ToDateTime(TimeOnly.MinValue),
            TimeSpan.Zero);
}

public sealed record CreateSearchProfileModel(
    string Name,
    string Keywords,
    string? Location,
    bool IncludeRemote);

public sealed record UpdateSearchProfileModel(
    string Name,
    string Keywords,
    string? Location,
    bool IncludeRemote);

public sealed record StartSearchModel(
    Guid SearchProfileId,
    JobSourceType SourceType = JobSourceType.Jooble,
    SearchTriggerType TriggerType =
        SearchTriggerType.Manual,
    int MaxResults = 100);

public sealed record UpdateJobStatusModel(
    ApplicationStatus Status);

public sealed record UpdateJobViewedModel(
    bool IsViewed);

public sealed record UpdateJobSavedModel(
    bool IsSaved);

public sealed record UpdateJobIgnoredModel(
    bool IsIgnored);
