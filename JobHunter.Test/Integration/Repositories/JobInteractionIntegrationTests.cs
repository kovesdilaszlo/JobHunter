
using JobHunter.Application.DTOs;
using JobHunter.Application.Enums;
using JobHunter.Application.Services;
using JobHunter.Domain.Entities;
using JobHunter.Domain.Enums;
using JobHunter.Infrastructure.Repositories;
using JobHunter.Test.Integration;
using Xunit;

namespace JobHunter.Test.Integration.Repositories;

public sealed class JobInteractionIntegrationTests
{
    [Fact]
    public async Task SetViewedAsync_ExistingJob_PersistsViewingState()
    {
        using var database = new SqliteTestDatabase();

        var jobId = await SeedJobAsync(database);

        await using (
            var context = database.CreateContext())
        {
            var service =
                new JobInteractionService(
                    new JobRepository(context));

            var result =
                await service.SetViewedAsync(
                    jobId,
                    true);

            Assert.True(result);
        }

        await using (
            var context = database.CreateContext())
        {
            var repository =
                new JobRepository(context);

            var job =
                await repository.GetByIdAsync(jobId);

            Assert.NotNull(job);

            Assert.True(job.IsViewed);

            Assert.NotNull(job.FirstViewedAt);
            Assert.NotNull(job.LastViewedAt);
        }
    }

    [Fact]
    public async Task SetViewedAsync_False_PreservesViewingHistory()
    {
        using var database = new SqliteTestDatabase();

        var jobId = await SeedJobAsync(database);

        DateTimeOffset? firstViewedAt;

        DateTimeOffset? lastViewedAt;

        await using (
            var context = database.CreateContext())
        {
            var repository =
                new JobRepository(context);

            var service =
                new JobInteractionService(repository);

            await service.SetViewedAsync(
                jobId,
                true);

            var job =
                await repository.GetByIdAsync(jobId);

            Assert.NotNull(job);

            firstViewedAt = job.FirstViewedAt;

            lastViewedAt = job.LastViewedAt;
        }

        await using (
            var context = database.CreateContext())
        {
            var service =
                new JobInteractionService(
                    new JobRepository(context));

            await service.SetViewedAsync(
                jobId,
                false);
        }

        await using (
            var context = database.CreateContext())
        {
            var repository =
                new JobRepository(context);

            var job =
                await repository.GetByIdAsync(jobId);

            Assert.NotNull(job);

            Assert.False(job.IsViewed);

            Assert.Equal(
                firstViewedAt,
                job.FirstViewedAt);

            Assert.Equal(
                lastViewedAt,
                job.LastViewedAt);
        }
    }

    [Fact]
    public async Task SetSavedAsync_ExistingJob_PersistsBookmark()
    {
        using var database = new SqliteTestDatabase();

        var jobId = await SeedJobAsync(database);

        await using (
            var context = database.CreateContext())
        {
            var service =
                new JobInteractionService(
                    new JobRepository(context));

            var result =
                await service.SetSavedAsync(
                    jobId,
                    true);

            Assert.True(result);
        }

        await using (
            var context = database.CreateContext())
        {
            var repository =
                new JobRepository(context);

            var job =
                await repository.GetByIdAsync(jobId);

            Assert.NotNull(job);

            Assert.True(job.IsSaved);

            Assert.False(job.IsViewed);

            Assert.Equal(
                ApplicationStatus.New,
                job.Status);
        }
    }

    [Fact]
    public async Task SetIgnoredAsync_ExistingJob_PersistsIgnoredState()
    {
        using var database = new SqliteTestDatabase();

        var jobId = await SeedJobAsync(database);

        await using (
            var context = database.CreateContext())
        {
            var service =
                new JobInteractionService(
                    new JobRepository(context));

            var result =
                await service.SetIgnoredAsync(
                    jobId,
                    true);

            Assert.True(result);
        }

        await using (
            var context = database.CreateContext())
        {
            var repository =
                new JobRepository(context);

            var job =
                await repository.GetByIdAsync(jobId);

            Assert.NotNull(job);

            Assert.True(job.IsIgnored);

            Assert.False(job.IsArchived);
        }
    }

    [Fact]
    public async Task InteractionMethods_MissingJob_ReturnFalse()
    {
        using var database = new SqliteTestDatabase();

        await using var context =
            database.CreateContext();

        var service =
            new JobInteractionService(
                new JobRepository(context));

        var missingId = Guid.NewGuid();

        Assert.False(
            await service.SetViewedAsync(
                missingId,
                true));

        Assert.False(
            await service.SetSavedAsync(
                missingId,
                true));

        Assert.False(
            await service.SetIgnoredAsync(
                missingId,
                true));
    }

    [Fact]
    public async Task InteractionMethods_EmptyId_ThrowsException()
    {
        using var database = new SqliteTestDatabase();

        await using var context =
            database.CreateContext();

        var service =
            new JobInteractionService(
                new JobRepository(context));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.SetViewedAsync(
                Guid.Empty,
                true));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.SetSavedAsync(
                Guid.Empty,
                true));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.SetIgnoredAsync(
                Guid.Empty,
                true));
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsInteractionFields()
    {
        using var database = new SqliteTestDatabase();

        var jobId = await SeedJobAsync(database);

        await using (
            var context = database.CreateContext())
        {
            var service =
                new JobInteractionService(
                    new JobRepository(context));

            await service.SetViewedAsync(
                jobId,
                true);

            await service.SetSavedAsync(
                jobId,
                true);

            await service.SetIgnoredAsync(
                jobId,
                true);
        }

        await using (
            var context = database.CreateContext())
        {
            var repository =
                new JobRepository(context);

            var service = new JobService(
                repository,
                new DuplicateDetectionService(repository));

            var dto = await service.GetByIdAsync(jobId);

            Assert.NotNull(dto);

            Assert.True(dto.IsViewed);
            Assert.True(dto.IsSaved);
            Assert.True(dto.IsIgnored);

            Assert.NotNull(dto.FirstViewedAt);
            Assert.NotNull(dto.LastViewedAt);
        }
    }

    [Fact]
    public async Task RepeatImport_PreservesInteractionFlags()
    {
        using var database = new SqliteTestDatabase();

        var jobId = await SeedJobAsync(database);

        await using (
            var context = database.CreateContext())
        {
            var repository =
                new JobRepository(context);

            var interactionService =
                new JobInteractionService(repository);

            var jobService = new JobService(
                repository,
                new DuplicateDetectionService(repository));

            await interactionService.SetViewedAsync(
                jobId,
                true);

            await interactionService.SetSavedAsync(
                jobId,
                true);

            await interactionService.SetIgnoredAsync(
                jobId,
                true);

            await jobService.ChangeStatusAsync(
                jobId,
                ApplicationStatus.Applied);
        }

        await using (
            var context = database.CreateContext())
        {
            var repository =
                new JobRepository(context);

            var jobService = new JobService(
                repository,
                new DuplicateDetectionService(repository));

            var request = new CreateJobRequest(
                "Junior C# Developer",
                "Example Kft.",
                "Budapest",
                "Developer position",
                WorkArrangement.Hybrid,
                JobSourceType.Jooble,
                "https://example.com/jobs/123",
                "123");

            var result =
                await jobService.CreateAsync(request);

            Assert.False(result.WasCreated);

            Assert.Equal(
                DuplicateMatchType.ExternalId,
                result.MatchType);

            Assert.Equal(jobId, result.Job.Id);

            Assert.True(result.Job.IsViewed);
            Assert.True(result.Job.IsSaved);
            Assert.True(result.Job.IsIgnored);

            Assert.Equal(
                ApplicationStatus.Applied,
                result.Job.Status);

            var jobs =
                await repository.GetAllAsync();

            Assert.Single(jobs);
        }
    }

    private static async Task<Guid> SeedJobAsync(
        SqliteTestDatabase database)
    {
        var job = new JobPosting(
            "Junior C# Developer",
            "Example Kft.",
            "Budapest",
            "Developer position",
            WorkArrangement.Hybrid);

        job.AddSource(
            new JobPostingSource(
                JobSourceType.Jooble,
                "https://example.com/jobs/123",
                "123"));

        await using var context =
            database.CreateContext();

        var repository =
            new JobRepository(context);

        await repository.AddAsync(job);

        await repository.SaveChangesAsync();

        return job.Id;
    }
}
