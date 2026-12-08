using System.Net.Mail;
using JobHunter.Domain.Enums;

namespace JobHunter.Domain.Entities;

/// <summary>Single local professional profile and its evidence-bearing entries.</summary>
public sealed class ProfessionalProfile
{
    public const int LocalProfileId = 1;
    public const int MaxEntries = 200;

    private readonly List<ProfileEntry> _entries = new();

    public int Id { get; private set; }
    public Guid Version { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string? Email { get; private set; }
    public string? Phone { get; private set; }
    public string? Location { get; private set; }
    public string? Headline { get; private set; }
    public string? Summary { get; private set; }
    public string? PortfolioUrl { get; private set; }
    public string? LinkedInUrl { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public IReadOnlyCollection<ProfileEntry> Entries => _entries.AsReadOnly();

    private ProfessionalProfile() { }

    public ProfessionalProfile(ProfileIdentity identity,
        IReadOnlyList<ProfileEntryData> entries)
    {
        Id = LocalProfileId;
        Update(identity, entries);
    }

    public ProfileIdentity GetIdentity() => new(
        FullName, Email, Phone, Location, Headline, Summary,
        PortfolioUrl, LinkedInUrl);

    public void Update(ProfileIdentity identity,
        IReadOnlyList<ProfileEntryData> entries)
    {
        if (identity is null || entries is null)
            throw new ArgumentException("ProfileRequired");
        if (entries.Count > MaxEntries)
            throw new ArgumentException("ProfileTooManyEntries");

        // Validate the entire incoming graph before mutating tracked entities.
        var normalizedIdentity = NormalizeIdentity(identity);
        var normalized = entries.Select(NormalizeEntry).ToArray();
        if (normalized.Select(x => x.Id).Distinct().Count() != normalized.Length)
            throw new ArgumentException("ProfileDuplicateEntry");
        var byId = normalized.ToDictionary(x => x.Id);
        foreach (var item in normalized)
        {
            if (item.EvidenceEntryId is Guid targetId &&
                (!byId.TryGetValue(targetId, out var target) ||
                 target.Kind is not (ProfileEntryKind.Experience or ProfileEntryKind.Project)))
                throw new ArgumentException("ProfileInvalidEvidenceLink");
        }

        var existing = _entries.ToDictionary(x => x.Id);
        foreach (var item in normalized)
            if (existing.TryGetValue(item.Id, out var previous) && previous.Kind != item.Kind)
                throw new ArgumentException("ProfileEntryKindImmutable");

        FullName = normalizedIdentity.FullName;
        Email = normalizedIdentity.Email;
        Phone = normalizedIdentity.Phone;
        Location = normalizedIdentity.Location;
        Headline = normalizedIdentity.Headline;
        Summary = normalizedIdentity.Summary;
        PortfolioUrl = normalizedIdentity.PortfolioUrl;
        LinkedInUrl = normalizedIdentity.LinkedInUrl;

        _entries.RemoveAll(x => !byId.ContainsKey(x.Id));
        for (var index = 0; index < normalized.Length; index++)
        {
            var item = normalized[index];
            if (existing.TryGetValue(item.Id, out var entry))
                entry.Apply(item, index);
            else
                _entries.Add(new ProfileEntry(Id, item, index));
        }
        Version = Guid.NewGuid();
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private static ProfileIdentity NormalizeIdentity(ProfileIdentity identity)
    {
        var email = Text(identity.Email, 320);
        if (email is not null &&
            (!MailAddress.TryCreate(email, out var parsed) || parsed.Address != email))
            throw new ArgumentException("ProfileInvalidEmail");
        return new ProfileIdentity(
            Required(identity.FullName, 200, "ProfileNameRequired"),
            email, Text(identity.Phone, 80), Text(identity.Location, 200),
            Text(identity.Headline, 250), Text(identity.Summary, 5000),
            WebUrl(identity.PortfolioUrl), WebUrl(identity.LinkedInUrl));
    }

    private static ProfileEntryData NormalizeEntry(ProfileEntryData entry)
    {
        if (entry is null || entry.Id == Guid.Empty || !Enum.IsDefined(entry.Kind))
            throw new ArgumentException("ProfileInvalidEntry");
        var skill = entry.Kind == ProfileEntryKind.Skill;
        var language = entry.Kind == ProfileEntryKind.Language;
        var dated = entry.Kind is ProfileEntryKind.Experience or ProfileEntryKind.Education
            or ProfileEntryKind.Project or ProfileEntryKind.Certification;
        var title = Required(entry.Title, 250, "ProfileTitleRequired");
        var category = skill ? Required(entry.Category, 100, "ProfileCategoryRequired") : null;
        var level = (skill || language) ? Text(entry.Level, 40) : null;
        if (skill && level is not ("Beginner" or "Elementary" or "Intermediate" or "Advanced" or "Expert"))
            throw new ArgumentException("ProfileInvalidSkillLevel");
        if (language && level is not ("A1" or "A2" or "B1" or "B2" or "C1" or "C2" or "Native"))
            throw new ArgumentException("ProfileInvalidLanguageLevel");
        var start = dated ? entry.StartDate : null;
        var end = dated ? entry.EndDate : null;
        if (start == DateOnly.MinValue || end == DateOnly.MinValue ||
            (start.HasValue && end.HasValue && end.Value < start.Value))
            throw new ArgumentException("ProfileInvalidDates");
        var evidence = skill ? Text(entry.Evidence, 3000) : null;
        var url = WebUrl(entry.Url);
        var link = skill ? entry.EvidenceEntryId : null;
        var verified = skill && entry.IsVerified;
        if (verified && evidence is null && url is null && link is null)
            throw new ArgumentException("ProfileEvidenceRequired");
        return new ProfileEntryData(entry.Id, entry.Kind, title, category,
            dated ? Text(entry.Organization, 200) : null,
            level, Text(entry.Description, 5000), evidence, url,
            start, end, link, verified);
    }

    private static string Required(string? value, int maxLength, string error)
        => Text(value, maxLength) ?? throw new ArgumentException(error);

    private static string? Text(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        value = value.Trim();
        if (value.Length > maxLength)
            throw new ArgumentException("ProfileTextTooLong");
        return value;
    }

    private static string? WebUrl(string? value)
    {
        value = Text(value, 2048);
        if (value is null) return null;
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp) ||
            string.IsNullOrWhiteSpace(uri.Host) || !string.IsNullOrEmpty(uri.UserInfo))
            throw new ArgumentException("ProfileInvalidUrl");
        return value;
    }
}
