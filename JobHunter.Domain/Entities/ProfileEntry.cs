using JobHunter.Domain.Enums;

namespace JobHunter.Domain.Entities;

public sealed class ProfileEntry
{
    public Guid Id { get; private set; }
    public int ProfessionalProfileId { get; private set; }
    public ProfileEntryKind Kind { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Category { get; private set; }
    public string? Organization { get; private set; }
    public string? Level { get; private set; }
    public string? Description { get; private set; }
    public string? Evidence { get; private set; }
    public string? Url { get; private set; }
    public DateOnly? StartDate { get; private set; }
    public DateOnly? EndDate { get; private set; }
    public Guid? EvidenceEntryId { get; private set; }
    public bool IsVerified { get; private set; }
    public int SortOrder { get; private set; }

    private ProfileEntry() { }

    internal ProfileEntry(int profileId, ProfileEntryData data, int sortOrder)
    {
        Id = data.Id;
        ProfessionalProfileId = profileId;
        Kind = data.Kind;
        Apply(data, sortOrder);
    }

    internal void Apply(ProfileEntryData data, int sortOrder)
    {
        Title = data.Title;
        Category = data.Category;
        Organization = data.Organization;
        Level = data.Level;
        Description = data.Description;
        Evidence = data.Evidence;
        Url = data.Url;
        StartDate = data.StartDate;
        EndDate = data.EndDate;
        EvidenceEntryId = data.EvidenceEntryId;
        IsVerified = data.IsVerified;
        SortOrder = sortOrder;
    }

    public ProfileEntryData ToData() => new(Id, Kind, Title, Category,
        Organization, Level, Description, Evidence, Url, StartDate, EndDate,
        EvidenceEntryId, IsVerified);
}
