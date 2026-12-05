
namespace JobHunter.Presentation.Models;

public enum DuplicateMatchType
{
    None = 0,
    ExternalId = 1,
    NormalizedUrl = 2,
    PossibleMatch = 3
}

public sealed record UpdateJobDetailsModel(
    string Title,
    string? Company,
    string? Location,
    string Description,
    WorkArrangement WorkArrangement);

public sealed record ManualJobImportModel(
    string Title,
    string? Company,
    string? Location,
    string Description,
    WorkArrangement WorkArrangement,
    string SourceUrl);

public sealed record CreateJobResultModel(
    JobModel Job,
    bool WasCreated,
    bool SourceWasAdded,
    DuplicateMatchType MatchType,
    Guid? PossibleDuplicateJobId);
