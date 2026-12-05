
using JobHunter.Application.DTOs;
using JobHunter.Application.Enums;
using JobHunter.Application.Services;
using JobHunter.Domain.Entities;
using JobHunter.Domain.Enums;
using JobHunter.Infrastructure.Concurrency;
using JobHunter.Infrastructure.Persistence;
using JobHunter.Infrastructure.Repositories;
using JobHunter.Test.Integration;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace JobHunter.Test.Integration.Repositories;

public sealed class JobEditingIntegrationTests
{
    [Fact]
    public async Task UpdateDetails_PersistsAndPreservesApplication()
    {
        using var database = new SqliteTestDatabase();

        Guid jobId;
        Guid sourceId;
        Guid applicationId;

        await using (var context = database.CreateContext())
        {
            var job = new JobPosting(
                "Junior Developer",
                null,
                null,
                "Original description",
                WorkArrangement.Unknown);

            var source = new JobPostingSource(
                JobSourceType.Jooble,
                "https://example.com/jobs/123",
                "123");

            job.AddSource(source);

            job.MarkAsViewed();
            job.SetSaved(true);
            job.SetIgnored(true);

            context.JobPostings.Add(job);

            await context.SaveChangesAsync();

            var applicationService =
                new JobApplicationService(
                    new JobApplicationRepository(context),
                    new JobRepository(context));

            var application =
                await applicationService.CreateAsync(
                    new CreateJobApplicationRequest(
                        job.Id,
                        ApplicationStage.InterviewScheduled));

            Assert.NotNull(application);

            jobId = job.Id;
            sourceId = source.Id;
            applicationId = application.Id;
        }

        await using (var context = database.CreateContext())
        {
            var service = CreateService(context);

            var request = new UpdateJobDetailsRequest(
                "Junior C# Developer",
                "Updated Company",
                "Budapest",
                "Updated description",
                WorkArrangement.Hybrid);

            var result =
                await service.UpdateDetailsAsync(
                    jobId,
                    request);

            Assert.True(result);
        }

        await using (var context = database.CreateContext())
        {
            var repository =
                new JobRepository(context);

            var job =
                await repository.GetByIdAsync(jobId);

            Assert.NotNull(job);

            Assert.Equal(
                "Junior C# Developer",
                job.Title);

            Assert.Equal(
                "Updated Company",
                job.Company);

            Assert.Equal("Budapest", job.Location);

            Assert.Equal(
                "Updated description",
                job.Description);

            Assert.True(job.IsViewed);
            Assert.True(job.IsSaved);
            Assert.True(job.IsIgnored);

            Assert.NotNull(job.FirstViewedAt);
            Assert.NotNull(job.LastViewedAt);

            Assert.Single(job.Sources);

            Assert.Equal(
                sourceId,
                job.Sources.Single().Id);

            var application =
                await context.JobApplications.SingleAsync(
                    x => x.Id == applicationId);

            Assert.Equal(
                ApplicationStage.InterviewScheduled,
                application.Stage);

            var history =
                await context.ApplicationStatusHistories
                    .Where(x =>
                        x.ApplicationId == applicationId)
                    .ToListAsync();

            Assert.Single(history);
        }
    }

    [Fact]
    public async Task UpdateDetails_MissingJob_ReturnsFalse()
    {
        using var database = new SqliteTestDatabase();

        await using var context =
            database.CreateContext();

        var service = CreateService(context);

        var result =
            await service.UpdateDetailsAsync(
                Guid.NewGuid(),
                new UpdateJobDetailsRequest(
                    "Developer",
                    null,
                    null,
                    string.Empty,
                    WorkArrangement.Unknown));

        Assert.False(result);
    }

    [Fact]
    public async Task ManualImport_ValidData_CreatesJob()
    {
        using var database = new SqliteTestDatabase();

        Guid jobId;

        await using (var context = database.CreateContext())
        {
            var service = CreateService(context);

            var result =
                await service.ImportManualAsync(
                    CreateManualRequest());

            Assert.True(result.WasCreated);
            Assert.True(result.SourceWasAdded);

            Assert.Single(result.Job.Sources);

            Assert.Equal(
                JobSourceType.Manual,
                result.Job.Sources.Single().SourceType);

            jobId = result.Job.Id;
        }

        await using (var context = database.CreateContext())
        {
            var repository =
                new JobRepository(context);

            var job =
                await repository.GetByIdAsync(jobId);

            Assert.NotNull(job);

            Assert.Equal(
                "Junior Developer",
                job.Title);

            Assert.Null(job.Company);
            Assert.Null(job.Location);

            Assert.False(job.IsViewed);

            Assert.Single(job.Sources);
        }
    }

    [Fact]
    public async Task ManualImport_RepeatedUrl_ReturnsExistingJob()
    {
        using var database = new SqliteTestDatabase();

        Guid firstId;

        await using (var context = database.CreateContext())
        {
            var service = CreateService(context);

            var first =
                await service.ImportManualAsync(
                    CreateManualRequest());

            firstId = first.Job.Id;

            Assert.True(first.WasCreated);
        }

        await using (var context = database.CreateContext())
        {
            var service = CreateService(context);

            var second =
                await service.ImportManualAsync(
                    CreateManualRequest());

            Assert.False(second.WasCreated);

            Assert.Equal(
                DuplicateMatchType.NormalizedUrl,
                second.MatchType);

            Assert.Equal(firstId, second.Job.Id);

            Assert.Single(
                await context.JobPostings.ToListAsync());

            Assert.Single(
                await context.JobPostingSources.ToListAsync());
        }
    }

    [Fact]
    public async Task ManualImport_ExistingJoobleUrl_PreservesJob()
    {
        using var database = new SqliteTestDatabase();

        Guid originalId;

        await using (var context = database.CreateContext())
        {
            var job = new JobPosting(
                "Original Developer",
                "Original Company",
                "Budapest",
                "Original description",
                WorkArrangement.Hybrid);

            job.AddSource(
                new JobPostingSource(
                    JobSourceType.Jooble,
                    "https://example.com/jobs/123",
                    "123"));

            job.SetSaved(true);

            context.JobPostings.Add(job);

            await context.SaveChangesAsync();

            originalId = job.Id;
        }

        await using (var context = database.CreateContext())
        {
            var service = CreateService(context);

            var result =
                await service.ImportManualAsync(
                    CreateManualRequest());

            Assert.False(result.WasCreated);

            Assert.Equal(
                originalId,
                result.Job.Id);

            Assert.Equal(
                "Original Developer",
                result.Job.Title);

            Assert.True(result.Job.IsSaved);
            Assert.True(result.SourceWasAdded);
        }

        await using (var context = database.CreateContext())
        {
            var repository =
                new JobRepository(context);

            var jobs =
                await repository.GetAllAsync();

            Assert.Single(jobs);

            Assert.Equal(2, jobs[0].Sources.Count);

            Assert.Contains(
                jobs[0].Sources,
                x => x.SourceType == JobSourceType.Jooble);

            Assert.Contains(
                jobs[0].Sources,
                x => x.SourceType == JobSourceType.Manual);
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-a-url")]
    [InlineData("javascript:alert(1)")]
    [InlineData("file:///example.txt")]
    public async Task ManualImport_InvalidUrl_Throws(
        string url)
    {
        using var database = new SqliteTestDatabase();

        await using var context =
            database.CreateContext();

        var service = CreateService(context);

        var request =
            CreateManualRequest() with
            {
                SourceUrl = url
            };

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.ImportManualAsync(request));

        Assert.Empty(
            await context.JobPostings.ToListAsync());
    }

    [Fact]
    public async Task ManualImport_SimilarMetadata_KeepsSeparateJobs()
    {
        using var database = new SqliteTestDatabase();

        Guid originalId;

        await using (var context = database.CreateContext())
        {
            var service = CreateService(context);

            var first =
                await service.ImportManualAsync(
                    CreateManualRequest() with
                    {
                        Company = "Example Kft.",
                        Location = "Budapest"
                    });

            originalId = first.Job.Id;
        }

        await using (var context = database.CreateContext())
        {
            var service = CreateService(context);

            var second =
                await service.ImportManualAsync(
                    CreateManualRequest() with
                    {
                        Company = "Example Kft.",
                        Location = "Budapest",
                        SourceUrl =
                            "https://example.com/jobs/456"
                    });

            Assert.True(second.WasCreated);

            Assert.Equal(
                DuplicateMatchType.PossibleMatch,
                second.MatchType);

            Assert.Equal(
                originalId,
                second.PossibleDuplicateJobId);

            Assert.NotEqual(
                originalId,
                second.Job.Id);

            Assert.Equal(
                2,
                await context.JobPostings.CountAsync());
        }
    }

    private static ManualJobImportRequest
        CreateManualRequest()
    {
        return new ManualJobImportRequest(
            "Junior Developer",
            null,
            null,
            "Developer position",
            WorkArrangement.Unknown,
            "https://example.com/jobs/123");
    }

    private static JobEditingService CreateService(
        JobHunterDbContext context)
    {
        var repository =
            new JobRepository(context);

        var duplicateService =
            new DuplicateDetectionService(
                repository);

        var jobService =
            new JobService(
                repository,
                duplicateService);

        return new JobEditingService(
            repository,
            jobService,
            new JobImportLock());
    }
}
