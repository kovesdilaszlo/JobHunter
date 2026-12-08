using JobHunter.Application.DTOs;
using JobHunter.Application.Exceptions;
using JobHunter.Application.Services;
using JobHunter.Domain.Entities;
using JobHunter.Domain.Enums;
using JobHunter.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace JobHunter.Test.Integration.Services;

public sealed class ProfessionalProfileIntegrationTests
{
    private static readonly ProfileIdentity Identity = new("Test Developer");
    private static ProfileEntryData Entry(ProfileEntryKind kind) => new(Guid.NewGuid(), kind,
        kind.ToString(), Category: kind == ProfileEntryKind.Skill ? "Technical" : null,
        Level: kind == ProfileEntryKind.Skill ? "Intermediate" : kind == ProfileEntryKind.Language ? "B2" : null);

    [Fact]
    public async Task Get_MissingProfile_ReturnsNullWithoutCreatingData()
    {
        using var db = new SqliteTestDatabase();
        using var context = db.CreateContext();
        var service = new ProfessionalProfileService(new ProfessionalProfileRepository(context));
        Assert.Null(await service.GetAsync());
        Assert.Empty(await context.ProfessionalProfiles.ToListAsync());
    }

    [Fact]
    public async Task Save_PersistsIdentityAndAllSixEntryKinds()
    {
        using var db = new SqliteTestDatabase();
        var entries = Enum.GetValues<ProfileEntryKind>().Select(Entry).ToArray();
        using (var context = db.CreateContext())
        {
            var service = new ProfessionalProfileService(new ProfessionalProfileRepository(context));
            await service.SaveAsync(new(null, Identity, entries));
        }
        using var read = db.CreateContext();
        var saved = await new ProfessionalProfileService(new ProfessionalProfileRepository(read)).GetAsync();
        Assert.NotNull(saved);
        Assert.Equal(Identity.FullName, saved.Identity.FullName);
        Assert.Equal(entries.Select(x => x.Id).ToArray(), saved.Entries.Select(x => x.Id).ToArray());
        Assert.Equal(6, await read.ProfileEntries.CountAsync());
    }

    [Fact]
    public async Task Save_UpdatesAddsAndRemovesEntriesAtomically()
    {
        using var db = new SqliteTestDatabase();
        var first = Entry(ProfileEntryKind.Skill);
        var removed = Entry(ProfileEntryKind.Language);
        var added = Entry(ProfileEntryKind.Project);
        Guid version;
        using (var context = db.CreateContext())
        {
            var service = new ProfessionalProfileService(new ProfessionalProfileRepository(context));
            version = (await service.SaveAsync(new(null, Identity, [first, removed]))).Version;
        }
        using (var context = db.CreateContext())
        {
            var service = new ProfessionalProfileService(new ProfessionalProfileRepository(context));
            var result = await service.SaveAsync(new(version, Identity with { Headline = "New" },
                [first with { Level = "Advanced", EvidenceEntryId = added.Id, IsVerified = true }, added]));
            Assert.NotEqual(version, result.Version);
        }
        using var read = db.CreateContext();
        var saved = await new ProfessionalProfileService(new ProfessionalProfileRepository(read)).GetAsync();
        Assert.NotNull(saved);
        Assert.Equal("New", saved.Identity.Headline);
        Assert.Equal(2, saved.Entries.Count);
        var updated = saved.Entries.Single(x => x.Id == first.Id);
        Assert.Equal("Advanced", updated.Level);
        Assert.Equal(added.Id, updated.EvidenceEntryId);
        Assert.True(updated.IsVerified);
        Assert.DoesNotContain(await read.ProfileEntries.ToListAsync(), x => x.Id == removed.Id);
    }

    [Fact]
    public async Task Save_ExistingProfileWithNoVersion_Conflicts()
    {
        using var db = new SqliteTestDatabase();
        using var context = db.CreateContext();
        var service = new ProfessionalProfileService(new ProfessionalProfileRepository(context));
        await service.SaveAsync(new(null, Identity, []));
        await Assert.ThrowsAsync<ProfileConflictException>(() => service.SaveAsync(new(null, Identity, [])));
        Assert.Equal(1, await context.ProfessionalProfiles.CountAsync());
    }

    [Fact]
    public async Task Save_StaleClientVersion_Conflicts()
    {
        using var db = new SqliteTestDatabase();
        using var context = db.CreateContext();
        var service = new ProfessionalProfileService(new ProfessionalProfileRepository(context));
        var first = await service.SaveAsync(new(null, Identity, []));
        await service.SaveAsync(new(first.Version, Identity with { Headline = "New" }, []));
        await Assert.ThrowsAsync<ProfileConflictException>(() => service.SaveAsync(new(first.Version, Identity, [])));
    }

    [Fact]
    public async Task Repository_ConcurrentTrackedChanges_RejectSecondSave()
    {
        using var db = new SqliteTestDatabase();
        using (var setup = db.CreateContext())
            await new ProfessionalProfileService(new ProfessionalProfileRepository(setup)).SaveAsync(new(null, Identity, []));
        using var firstContext = db.CreateContext();
        using var secondContext = db.CreateContext();
        var firstRepo = new ProfessionalProfileRepository(firstContext);
        var secondRepo = new ProfessionalProfileRepository(secondContext);
        var first = await firstRepo.GetAsync();
        var second = await secondRepo.GetAsync();
        first!.Update(Identity with { Headline = "First" }, []);
        second!.Update(Identity with { Headline = "Second" }, [Entry(ProfileEntryKind.Project)]);
        await firstRepo.SaveChangesAsync();
        await Assert.ThrowsAsync<ProfileConflictException>(() => secondRepo.SaveChangesAsync());
        using var read = db.CreateContext();
        Assert.Equal("First", (await read.ProfessionalProfiles.SingleAsync()).Headline);
        Assert.Empty(await read.ProfileEntries.ToListAsync());
    }

    [Fact]
    public async Task Delete_RejectsStaleVersionAndCascadesForCurrentVersion()
    {
        using var db = new SqliteTestDatabase();
        Guid version;
        using (var context = db.CreateContext())
        {
            var service = new ProfessionalProfileService(new ProfessionalProfileRepository(context));
            var saved = await service.SaveAsync(new(null, Identity, [Entry(ProfileEntryKind.Project)]));
            version = saved.Version;
            await Assert.ThrowsAsync<ProfileConflictException>(() => service.DeleteAsync(Guid.NewGuid()));
        }
        using (var context = db.CreateContext())
            Assert.True(await new ProfessionalProfileService(new ProfessionalProfileRepository(context)).DeleteAsync(version));
        using var read = db.CreateContext();
        Assert.Empty(await read.ProfessionalProfiles.ToListAsync());
        Assert.Empty(await read.ProfileEntries.ToListAsync());
    }

    [Fact]
    public async Task Delete_MissingProfile_ReturnsFalse()
    {
        using var db = new SqliteTestDatabase();
        using var context = db.CreateContext();
        Assert.False(await new ProfessionalProfileService(new ProfessionalProfileRepository(context)).DeleteAsync(Guid.NewGuid()));
    }
}
