
using JobHunter.Domain.Enums;

namespace JobHunter.Domain.Entities;

public class JobPosting
{
    private readonly List<JobPostingSource> _sources = new();

    private JobPosting()
    {
        // Required by EF Core.
    }

    public JobPosting(
        string title,
        string? company,
        string? location,
        string description,
        WorkArrangement workArrangement)
    {
        SetDetails(
            title,
            company,
            location,
            description,
            workArrangement);

        Id = Guid.NewGuid();

        Status = ApplicationStatus.New;
        DiscoveredAt = DateTimeOffset.UtcNow;

        IsViewed = false;
        IsSaved = false;
        IsIgnored = false;
        IsArchived = false;
    }

    public Guid Id { get; private set; }

    public string Title { get; private set; }
        = string.Empty;

    public string? Company { get; private set; }

    public string? Location { get; private set; }

    public string Description { get; private set; }
        = string.Empty;

    public WorkArrangement WorkArrangement
    {
        get;
        private set;
    }

    public ApplicationStatus Status
    {
        get;
        private set;
    }

    public DateTimeOffset DiscoveredAt
    {
        get;
        private set;
    }

    public DateTimeOffset? PublishedAt
    {
        get;
        private set;
    }

    public bool IsViewed { get; private set; }

    public DateTimeOffset? FirstViewedAt
    {
        get;
        private set;
    }

    public DateTimeOffset? LastViewedAt
    {
        get;
        private set;
    }

    public bool IsSaved { get; private set; }

    public bool IsIgnored { get; private set; }

    public bool IsArchived { get; private set; }

    public DateTimeOffset? ArchivedAt
    {
        get;
        private set;
    }

    public IReadOnlyCollection<JobPostingSource> Sources =>
        _sources.AsReadOnly();

    // Job details

    public void UpdateDetails(
        string title,
        string? company,
        string? location,
        string description,
        WorkArrangement workArrangement)
    {
        SetDetails(
            title,
            company,
            location,
            description,
            workArrangement);
    }

    // Viewing

    public void MarkAsViewed()
    {
        var now = DateTimeOffset.UtcNow;

        IsViewed = true;

        FirstViewedAt ??= now;

        LastViewedAt = now;
    }

    public void MarkAsUnread()
    {
        IsViewed = false;
    }

    // Interaction flags

    public void SetSaved(bool isSaved)
    {
        IsSaved = isSaved;
    }

    public void SetIgnored(bool isIgnored)
    {
        IsIgnored = isIgnored;
    }

    // Legacy application status

    public void ChangeStatus(ApplicationStatus status)
    {
        if (!Enum.IsDefined(status))
        {
            throw new ArgumentOutOfRangeException(
                nameof(status));
        }

        Status = status;

        if (status == ApplicationStatus.Saved)
        {
            IsSaved = true;
        }
    }

    // Archive management

    public void Archive()
    {
        if (IsArchived)
            return;

        IsArchived = true;

        ArchivedAt = DateTimeOffset.UtcNow;
    }

    public void Restore()
    {
        if (!IsArchived)
            return;

        IsArchived = false;

        ArchivedAt = null;
    }

    // Source management

    public void AddSource(JobPostingSource source)
    {
        ArgumentNullException.ThrowIfNull(source);

        var alreadyExists = _sources.Any(existing =>
            existing.SourceType == source.SourceType &&
            string.Equals(
                existing.NormalizedUrl,
                source.NormalizedUrl,
                StringComparison.Ordinal));

        if (alreadyExists)
        {
            throw new InvalidOperationException(
                "The job source already exists.");
        }

        source.AssignToJob(Id);

        _sources.Add(source);
    }

    // Validation and normalization

    private void SetDetails(
        string title,
        string? company,
        string? location,
        string description,
        WorkArrangement workArrangement)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException(
                "Title cannot be empty.",
                nameof(title));
        }

        if (!Enum.IsDefined(workArrangement))
        {
            throw new ArgumentOutOfRangeException(
                nameof(workArrangement));
        }

        var normalizedTitle = title.Trim();

        if (normalizedTitle.Length > 300)
        {
            throw new ArgumentException(
                "Title cannot exceed 300 characters.",
                nameof(title));
        }

        var normalizedCompany =
            NormalizeOptional(
                company,
                200,
                nameof(company));

        var normalizedLocation =
            NormalizeOptional(
                location,
                200,
                nameof(location));

        Title = normalizedTitle;

        Company = normalizedCompany;

        Location = normalizedLocation;

        Description = description ?? string.Empty;

        WorkArrangement = workArrangement;
    }

    private static string? NormalizeOptional(
        string? value,
        int maxLength,
        string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var normalized = value.Trim();

        if (normalized.Length > maxLength)
        {
            throw new ArgumentException(
                $"Value cannot exceed {maxLength} characters.",
                parameterName);
        }

        return normalized;
    }
}
