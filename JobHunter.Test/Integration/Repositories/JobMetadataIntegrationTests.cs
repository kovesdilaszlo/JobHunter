
using JobHunter.Application.DTOs;
using JobHunter.Application.Enums;
using JobHunter.Application.Services;
using JobHunter.Domain.Entities;
using JobHunter.Domain.Enums;
using JobHunter.Infrastructure.Repositories;
using JobHunter.Test.Integration;
using Xunit;

namespace JobHunter.Test.Integration.Repositories;

public sealed class JobMetadataIntegrationTests
{
    [Fact]
    public async Task AddAsync_MissingMetadata_PersistsNullValues()
    {
        using var database =
            new SqliteTestDatabase();

        var job = new JobPosting(
            "Junior Developer",
            null,
            null,
            "Developer position",
            WorkArrangement.Unknown);

        job.AddSource(
            new JobPostingSource(
                JobSourceType.Jooble,
                "https://example.com/jobs/123",
                "123"));

        await using (
            var context = database.CreateContext())
        {
            var repository =
                new JobRepository(context);

            await repository.AddAsync(job);

            await repository.SaveChangesAsync();
        }

        await using (
            var context = database.CreateContext())
        {
            var repository =
                new JobRepository(context);

            var persistedJob =
                await repository.GetByIdAsync(job.Id);

            Assert.NotNull(persistedJob);

            Assert.Null(persistedJob.Company);

            Assert.Null(persistedJob.Location);

            Assert.Equal(
                "Junior Developer",
                persistedJob.Title);

            Assert.Single(persistedJob.Sources);
        }
    }

    [Fact]
    public async Task CreateAsync_MissingMetadata_CreatesJob()
    {
        using var database =
            new SqliteTestDatabase();

        Guid jobId;

        await using (
            var context = database.CreateContext())
        {
            var repository =
                new JobRepository(context);

            var duplicateService =
                new DuplicateDetectionService(
                    repository);

            var service =
                new JobService(
                    repository,
                    duplicateService);

            var request = new CreateJobRequest(
                "Junior Developer",
                null,
                null,
                "Developer position",
                WorkArrangement.Unknown,
                JobSourceType.Jooble,
                "https://example.com/jobs/123",
                "123");

            var result =
                await service.CreateAsync(request);

            Assert.True(result.WasCreated);

            Assert.Null(result.Job.Company);

            Assert.Null(result.Job.Location);

            jobId = result.Job.Id;
        }

        await using (
            var context = database.CreateContext())
        {
            var repository =
                new JobRepository(context);

            var persistedJob =
                await repository.GetByIdAsync(jobId);

            Assert.NotNull(persistedJob);

            Assert.Null(persistedJob.Company);

            Assert.Null(persistedJob.Location);
        }
    }

    [Fact]
    public async Task CreateAsync_MissingMetadata_RepeatImportIsDuplicate()
    {
        using var database =
            new SqliteTestDatabase();

        var request = new CreateJobRequest(
            "Junior Developer",
            null,
            null,
            "Developer position",
            WorkArrangement.Unknown,
            JobSourceType.Jooble,
            "https://example.com/jobs/123",
            "123");

        await using (
            var context = database.CreateContext())
        {
            var repository =
                new JobRepository(context);

            var service = new JobService(
                repository,
                new DuplicateDetectionService(
                    repository));

            var firstResult =
                await service.CreateAsync(request);

            Assert.True(firstResult.WasCreated);
        }

        await using (
            var context = database.CreateContext())
        {
            var repository =
                new JobRepository(context);

            var service = new JobService(
                repository,
                new DuplicateDetectionService(
                    repository));

            var secondResult =
                await service.CreateAsync(request);

            Assert.False(secondResult.WasCreated);

            Assert.Equal(
                DuplicateMatchType.ExternalId,
                secondResult.MatchType);

            var jobs =
                await repository.GetAllAsync();

            Assert.Single(jobs);

            Assert.Single(jobs[0].Sources);
        }
    }
}
