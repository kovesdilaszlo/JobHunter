
using JobHunter.Application.DTOs;
using JobHunter.Application.Enums;
using JobHunter.Application.Interfaces;
using JobHunter.Application.Services;
using JobHunter.Domain.Entities;
using JobHunter.Domain.Enums;
using Xunit;

namespace JobHunter.Test.Application.Services;

public sealed class DuplicateDetectionMissingMetadataTests
{
    [Theory]
    [InlineData(null, "Budapest")]
    [InlineData("Example Kft.", null)]
    [InlineData(null, null)]
    public async Task CheckAsync_MissingMetadata_DoesNotMatch(
        string? company,
        string? location)
    {
        var existingJob = CreateJob(
            company,
            location);

        var service =
            new DuplicateDetectionService(
                new FakeRepository(existingJob));

        var request =
            new DuplicateCheckRequest(
                JobSourceType.Jooble,
                "new-id",
                "https://example.com/jobs/new",
                "Junior Developer",
                company,
                location);

        var result =
            await service.CheckAsync(request);

        Assert.Equal(
            DuplicateMatchType.None,
            result.MatchType);

        Assert.Null(result.ExistingJobId);
    }

    [Fact]
    public async Task CheckAsync_MissingCompany_SameExternalId_IsDuplicate()
    {
        var existingJob = CreateJob(
            null,
            "Budapest");

        var service =
            new DuplicateDetectionService(
                new FakeRepository(existingJob));

        var request =
            new DuplicateCheckRequest(
                JobSourceType.Jooble,
                "existing-id",
                "https://example.com/jobs/new",
                "Junior Developer",
                null,
                "Budapest");

        var result =
            await service.CheckAsync(request);

        Assert.Equal(
            DuplicateMatchType.ExternalId,
            result.MatchType);

        Assert.Equal(
            existingJob.Id,
            result.ExistingJobId);

        Assert.True(result.IsConfirmedDuplicate);
    }

    [Fact]
    public async Task CheckAsync_MissingMetadata_SameUrl_IsDuplicate()
    {
        var existingJob =
            CreateJob(null, null);

        var service =
            new DuplicateDetectionService(
                new FakeRepository(existingJob));

        var request =
            new DuplicateCheckRequest(
                JobSourceType.Jooble,
                "new-id",
                "https://example.com/jobs/existing",
                "Junior Developer",
                null,
                null);

        var result =
            await service.CheckAsync(request);

        Assert.Equal(
            DuplicateMatchType.NormalizedUrl,
            result.MatchType);

        Assert.True(result.IsConfirmedDuplicate);
    }

    [Fact]
    public async Task CheckAsync_CompleteMetadata_ReturnsPossibleMatch()
    {
        var existingJob = CreateJob(
            "Example Kft.",
            "Budapest");

        var service =
            new DuplicateDetectionService(
                new FakeRepository(existingJob));

        var request =
            new DuplicateCheckRequest(
                JobSourceType.Jooble,
                "new-id",
                "https://example.com/jobs/new",
                "Junior Developer",
                "Example Kft.",
                "Budapest");

        var result =
            await service.CheckAsync(request);

        Assert.Equal(
            DuplicateMatchType.PossibleMatch,
            result.MatchType);

        Assert.Equal(
            existingJob.Id,
            result.ExistingJobId);

        Assert.False(result.IsConfirmedDuplicate);

        Assert.True(result.IsPossibleDuplicate);
    }

    private static JobPosting CreateJob(
        string? company,
        string? location)
    {
        var job = new JobPosting(
            "Junior Developer",
            company,
            location,
            "Description",
            WorkArrangement.Unknown);

        job.AddSource(
            new JobPostingSource(
                JobSourceType.Jooble,
                "https://example.com/jobs/existing",
                "existing-id"));

        return job;
    }

    private sealed class FakeRepository
        : IJobRepository
    {
        private readonly List<JobPosting> _jobs;

        public FakeRepository(
            params JobPosting[] jobs)
        {
            _jobs = jobs.ToList();
        }

        public Task<JobPosting?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(
                _jobs.FirstOrDefault(x => x.Id == id));
        }

        public Task<IReadOnlyList<JobPosting>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<JobPosting>>(
                _jobs.ToList());
        }

        public Task AddAsync(
            JobPosting job,
            CancellationToken cancellationToken = default)
        {
            _jobs.Add(job);

            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }
    }
}
