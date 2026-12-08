using JobHunter.Domain.Entities;
using JobHunter.Domain.Enums;
using Xunit;

namespace JobHunter.Test.Domain.Entities;

public sealed class ProfessionalProfileTests
{
    private static readonly ProfileIdentity Identity = new("Test Developer");
    private static ProfileEntryData Skill(Guid? id = null) => new(
        id ?? Guid.NewGuid(), ProfileEntryKind.Skill, "C#", Category: "Programming", Level: "Advanced");

    [Fact]
    public void Create_TrimsIdentityAndLeavesMissingFieldsNull()
    {
        var profile = new ProfessionalProfile(new ProfileIdentity("  Test Developer  ", Location: " "), []);
        Assert.Equal(ProfessionalProfile.LocalProfileId, profile.Id);
        Assert.Equal("Test Developer", profile.FullName);
        Assert.Null(profile.Location);
        Assert.NotEqual(Guid.Empty, profile.Version);
        Assert.Empty(profile.Entries);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_RequiresName(string name) => Assert.Throws<ArgumentException>(() =>
        new ProfessionalProfile(new ProfileIdentity(name), []));

    [Fact]
    public void Create_RejectsInvalidEmail() => Assert.Throws<ArgumentException>(() =>
        new ProfessionalProfile(Identity with { Email = "not-an-email" }, []));

    [Theory]
    [InlineData("javascript:alert(1)")]
    [InlineData("file:///tmp/evidence")]
    [InlineData("https://user:password@example.com")]
    [InlineData("relative/path")]
    public void Create_RejectsUnsafeUrls(string url) => Assert.Throws<ArgumentException>(() =>
        new ProfessionalProfile(Identity with { PortfolioUrl = url }, []));

    [Fact]
    public void Create_AllowsSafeUrlAndOptionalContactData()
    {
        var profile = new ProfessionalProfile(Identity with
        { Email = "test@example.com", PortfolioUrl = "https://example.com/portfolio" }, []);
        Assert.Equal("test@example.com", profile.Email);
        Assert.Equal("https://example.com/portfolio", profile.PortfolioUrl);
        Assert.Null(profile.Phone);
    }

    [Fact]
    public void Skill_RequiresCategory() => Assert.Throws<ArgumentException>(() =>
        new ProfessionalProfile(Identity, [Skill() with { Category = null }]));

    [Theory]
    [InlineData(null)]
    [InlineData("C2")]
    [InlineData("Super expert")]
    public void Skill_RequiresKnownLevel(string? level) => Assert.Throws<ArgumentException>(() =>
        new ProfessionalProfile(Identity, [Skill() with { Level = level }]));

    [Fact]
    public void Language_AcceptsCefrAndRejectsSkillLevel()
    {
        var language = new ProfileEntryData(Guid.NewGuid(), ProfileEntryKind.Language, "English", Level: "B2");
        var profile = new ProfessionalProfile(Identity, [language]);
        Assert.Equal("B2", Assert.Single(profile.Entries).Level);
        Assert.Throws<ArgumentException>(() => profile.Update(Identity, [language with { Level = "Expert" }]));
    }

    [Fact]
    public void VerifiedSkill_RequiresEvidence() => Assert.Throws<ArgumentException>(() =>
        new ProfessionalProfile(Identity, [Skill() with { IsVerified = true }]));

    [Fact]
    public void VerifiedSkill_AcceptsUserConfirmedProjectLink()
    {
        var project = new ProfileEntryData(Guid.NewGuid(), ProfileEntryKind.Project, "Demo project");
        var skill = Skill() with { IsVerified = true, EvidenceEntryId = project.Id };
        var profile = new ProfessionalProfile(Identity, [skill, project]);
        Assert.True(profile.Entries.Single(x => x.Id == skill.Id).IsVerified);
        Assert.Equal(project.Id, profile.Entries.Single(x => x.Id == skill.Id).EvidenceEntryId);
    }

    [Fact]
    public void Skill_RejectsDanglingEvidenceLink() => Assert.Throws<ArgumentException>(() =>
        new ProfessionalProfile(Identity, [Skill() with { EvidenceEntryId = Guid.NewGuid() }]));

    [Fact]
    public void Skill_RejectsEvidenceLinkToAnotherSkill()
    {
        var other = Skill() with { Title = "SQL" };
        Assert.Throws<ArgumentException>(() => new ProfessionalProfile(Identity,
            [other, Skill() with { EvidenceEntryId = other.Id }]));
    }

    [Fact]
    public void Experience_RejectsInvertedDates()
    {
        var entry = new ProfileEntryData(Guid.NewGuid(), ProfileEntryKind.Experience, "Developer",
            StartDate: new DateOnly(2025, 1, 1), EndDate: new DateOnly(2024, 1, 1));
        Assert.Throws<ArgumentException>(() => new ProfessionalProfile(Identity, [entry]));
    }

    [Fact]
    public void Education_UnknownDatesRemainUnknown()
    {
        var entry = new ProfileEntryData(Guid.NewGuid(), ProfileEntryKind.Education, "BSc");
        var actual = Assert.Single(new ProfessionalProfile(Identity, [entry]).Entries);
        Assert.Null(actual.StartDate);
        Assert.Null(actual.EndDate);
    }

    [Fact]
    public void Create_RejectsDuplicateEntryIdentifiers()
    {
        var entry = Skill();
        Assert.Throws<ArgumentException>(() => new ProfessionalProfile(Identity, [entry, entry]));
    }

    [Fact]
    public void Create_RejectsEmptyEntryIdentifier() => Assert.Throws<ArgumentException>(() =>
        new ProfessionalProfile(Identity, [Skill(Guid.Empty)]));

    [Fact]
    public void Create_RejectsInvalidEntryKind() => Assert.Throws<ArgumentException>(() =>
        new ProfessionalProfile(Identity, [Skill() with { Kind = (ProfileEntryKind)999 }]));

    [Fact]
    public void Create_RejectsOverlongFields() => Assert.Throws<ArgumentException>(() =>
        new ProfessionalProfile(Identity with { Summary = new string('a', 5001) }, []));

    [Fact]
    public void Create_RejectsTooManyEntries() => Assert.Throws<ArgumentException>(() =>
        new ProfessionalProfile(Identity, Enumerable.Range(0, ProfessionalProfile.MaxEntries + 1)
            .Select(_ => Skill()).ToArray()));

    [Fact]
    public void Update_ChangesVersionAndPreservesExistingEntryIdentity()
    {
        var entry = Skill();
        var profile = new ProfessionalProfile(Identity, [entry]);
        var oldVersion = profile.Version;
        var trackedEntry = Assert.Single(profile.Entries);
        profile.Update(Identity with { FullName = "Updated Name" }, [entry with { Level = "Expert" }]);
        Assert.NotEqual(oldVersion, profile.Version);
        Assert.Same(trackedEntry, Assert.Single(profile.Entries));
        Assert.Equal("Expert", trackedEntry.Level);
        Assert.Equal("Updated Name", profile.FullName);
    }

    [Fact]
    public void InvalidUpdate_DoesNotMutateProfile()
    {
        var entry = Skill();
        var profile = new ProfessionalProfile(Identity, [entry]);
        var version = profile.Version;
        Assert.Throws<ArgumentException>(() => profile.Update(Identity with { FullName = "Changed" },
            [entry with { IsVerified = true }]));
        Assert.Equal(Identity.FullName, profile.FullName);
        Assert.Equal(version, profile.Version);
        Assert.False(Assert.Single(profile.Entries).IsVerified);
    }

    [Fact]
    public void Update_RejectsChangingEntryKind()
    {
        var entry = Skill();
        var profile = new ProfessionalProfile(Identity, [entry]);
        Assert.Throws<ArgumentException>(() => profile.Update(Identity,
            [entry with { Kind = ProfileEntryKind.Project }]));
    }

    [Fact]
    public void Update_RejectsDeletionOfReferencedEvidenceUntilUnlinked()
    {
        var project = new ProfileEntryData(Guid.NewGuid(), ProfileEntryKind.Project, "Evidence");
        var skill = Skill() with { EvidenceEntryId = project.Id, IsVerified = true };
        var profile = new ProfessionalProfile(Identity, [project, skill]);
        Assert.Throws<ArgumentException>(() => profile.Update(Identity, [skill]));
        Assert.Equal(2, profile.Entries.Count);
        profile.Update(Identity, [skill with { EvidenceEntryId = null, IsVerified = false }]);
        Assert.Single(profile.Entries);
    }
}
