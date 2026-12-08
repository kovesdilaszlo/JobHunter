namespace JobHunter.Presentation.Models;

public enum ProfileEntryKind
{
    Skill = 0, Experience = 1, Education = 2, Project = 3,
    Language = 4, Certification = 5
}

public sealed class ProfileIdentityModel
{
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Location { get; set; }
    public string? Headline { get; set; }
    public string? Summary { get; set; }
    public string? PortfolioUrl { get; set; }
    public string? LinkedInUrl { get; set; }
}

public sealed class ProfileEntryModel
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public ProfileEntryKind Kind { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Category { get; set; }
    public string? Organization { get; set; }
    public string? Level { get; set; }
    public string? Description { get; set; }
    public string? Evidence { get; set; }
    public string? Url { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public Guid? EvidenceEntryId { get; set; }
    public bool IsVerified { get; set; }
}

public sealed class ProfessionalProfileModel
{
    public Guid? Version { get; set; }
    public ProfileIdentityModel Identity { get; set; } = new();
    public List<ProfileEntryModel> Entries { get; set; } = new();
    public DateTimeOffset? UpdatedAt { get; set; }
}

public sealed class ProfileRequestException(string code) : Exception(code)
{
    public string Code { get; } = code;
}
