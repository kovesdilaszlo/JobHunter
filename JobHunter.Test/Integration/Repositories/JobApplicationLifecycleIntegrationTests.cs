
using JobHunter.Application.DTOs;
using JobHunter.Application.Exceptions;
using JobHunter.Application.Services;
using JobHunter.Domain.Entities;
using JobHunter.Domain.Enums;
using JobHunter.Infrastructure.Repositories;
using JobHunter.Test.Integration;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace JobHunter.Test.Integration.Repositories;

public sealed class JobApplicationLifecycleIntegrationTests
{
    [Fact]
    public async Task CreateAsync_PersistsApplicationAndHistory()
    {
        using var database = new SqliteTestDatabase();

        var jobId = await SeedJobAsync(database);

        Guid applicationId;

        await using (var context = database.CreateContext())
        {
            var service = new JobApplicationService(
                new JobApplicationRepository(context),
                new JobRepository(context));

            var application = await service.CreateAsync(
                new CreateJobApplicationRequest(
                    jobId,
                    ApplicationStage.Applied));

            Assert.NotNull(application);

            applicationId = application.Id;
        }

        await using (var context = database.CreateContext())
        {
            var repository =
                new JobApplicationRepository(context);

            var application =
                await repository.GetByIdAsync(applicationId);

            Assert.NotNull(application);

            Assert.Equal(
                ApplicationStage.Applied,
                application.Stage);

            var history =
                await repository.GetHistoryAsync(
                    applicationId);

            Assert.Single(history);

            Assert.Equal(
                ApplicationStage.Applied,
                history[0].ToStage);

            Assert.Null(application.AppliedAt);
        }
    }

    [Fact]
    public async Task CreateAsync_MissingJob_ReturnsNull()
    {
        using var database = new SqliteTestDatabase();

        await using var context = database.CreateContext();

        var service = new JobApplicationService(
            new JobApplicationRepository(context),
            new JobRepository(context));

        var result = await service.CreateAsync(
            new CreateJobApplicationRequest(
                Guid.NewGuid(),
                ApplicationStage.Applied));

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_SecondApplication_ThrowsConflict()
    {
        using var database = new SqliteTestDatabase();

        var jobId = await SeedJobAsync(database);

        await using var context = database.CreateContext();

        var service = new JobApplicationService(
            new JobApplicationRepository(context),
            new JobRepository(context));

        var request =
            new CreateJobApplicationRequest(jobId);

        await service.CreateAsync(request);

        await Assert.ThrowsAsync<
            ApplicationAlreadyExistsException>(() =>
                service.CreateAsync(request));
    }

    [Fact]
    public async Task Database_DuplicateApplication_IsRejected()
    {
        using var database = new SqliteTestDatabase();

        var jobId = await SeedJobAsync(database);

        await using var context = database.CreateContext();

        context.JobApplications.Add(
            new JobApplication(jobId));

        await context.SaveChangesAsync();

        context.JobApplications.Add(
            new JobApplication(jobId));

        await Assert.ThrowsAsync<DbUpdateException>(
            async () => await context.SaveChangesAsync());
    }

    [Fact]
    public async Task ChangeStageAsync_PersistsCompleteLifecycle()
    {
        using var database = new SqliteTestDatabase();

        var jobId = await SeedJobAsync(database);

        Guid applicationId;

        await using (var context = database.CreateContext())
        {
            var service = new JobApplicationService(
                new JobApplicationRepository(context),
                new JobRepository(context));

            var application = await service.CreateAsync(
                new CreateJobApplicationRequest(
                    jobId,
                    ApplicationStage.Applied));

            Assert.NotNull(application);

            applicationId = application.Id;

            await service.ChangeStageAsync(
                applicationId,
                new UpdateApplicationStageRequest(
                    ApplicationStage.ResponseReceived));

            await service.ChangeStageAsync(
                applicationId,
                new UpdateApplicationStageRequest(
                    ApplicationStage.InterviewCompleted));

            await service.ChangeStageAsync(
                applicationId,
                new UpdateApplicationStageRequest(
                    ApplicationStage.RejectedAfterInterview,
                    Note: "Technical interview unsuccessful."));
        }

        await using (var context = database.CreateContext())
        {
            var service = new JobApplicationService(
                new JobApplicationRepository(context),
                new JobRepository(context));

            var application =
                await service.GetByIdAsync(applicationId);

            Assert.NotNull(application);

            Assert.Equal(
                ApplicationStage.RejectedAfterInterview,
                application.Stage);

            var history =
                await service.GetHistoryAsync(applicationId);

            Assert.NotNull(history);

            Assert.Equal(4, history.Count);

            Assert.Contains(
                history,
                x => x.ToStage ==
                    ApplicationStage.RejectedAfterInterview
                    && x.Note ==
                    "Technical interview unsuccessful.");

            var job = await context.JobPostings
                .SingleAsync(x => x.Id == jobId);

            Assert.Equal(
                ApplicationStatus.Rejected,
                job.Status);
        }
    }

    [Fact]
    public async Task ChangeStageAsync_SameStage_NoDuplicateHistory()
    {
        using var database = new SqliteTestDatabase();

        var jobId = await SeedJobAsync(database);

        await using var context = database.CreateContext();

        var service = new JobApplicationService(
            new JobApplicationRepository(context),
            new JobRepository(context));

        var application = await service.CreateAsync(
            new CreateJobApplicationRequest(
                jobId,
                ApplicationStage.Applied));

        Assert.NotNull(application);

        await service.ChangeStageAsync(
            application.Id,
            new UpdateApplicationStageRequest(
                ApplicationStage.Applied));

        var history =
            await service.GetHistoryAsync(application.Id);

        Assert.NotNull(history);

        Assert.Single(history);
    }

    [Fact]
    public async Task LegacyStatus_SameProjection_PreservesPreciseStage()
    {
        using var database = new SqliteTestDatabase();

        var jobId = await SeedJobAsync(database);

        await using var context = database.CreateContext();

        var service = new JobApplicationService(
            new JobApplicationRepository(context),
            new JobRepository(context));

        var application = await service.CreateAsync(
            new CreateJobApplicationRequest(
                jobId,
                ApplicationStage.RejectedAfterInterview));

        Assert.NotNull(application);

        await service.ChangeLegacyStatusAsync(
            jobId,
            ApplicationStatus.Rejected);

        var persisted =
            await service.GetByIdAsync(application.Id);

        Assert.NotNull(persisted);

        Assert.Equal(
            ApplicationStage.RejectedAfterInterview,
            persisted.Stage);
    }

    [Fact]
    public async Task LegacyStatus_Saved_DoesNotChangeApplicationStage()
    {
        using var database = new SqliteTestDatabase();

        var jobId = await SeedJobAsync(database);

        await using var context = database.CreateContext();

        var service = new JobApplicationService(
            new JobApplicationRepository(context),
            new JobRepository(context));

        var application = await service.CreateAsync(
            new CreateJobApplicationRequest(
                jobId,
                ApplicationStage.InterviewScheduled));

        Assert.NotNull(application);

        await service.ChangeLegacyStatusAsync(
            jobId,
            ApplicationStatus.Saved);

        var job = await context.JobPostings
            .SingleAsync(x => x.Id == jobId);

        var persisted =
            await service.GetByIdAsync(application.Id);

        Assert.NotNull(persisted);

        Assert.True(job.IsSaved);

        Assert.Equal(
            ApplicationStage.InterviewScheduled,
            persisted.Stage);
    }

    [Fact]
    public async Task ArchiveJob_PreservesApplicationHistory()
    {
        using var database = new SqliteTestDatabase();

        var jobId = await SeedJobAsync(database);

        await using var context = database.CreateContext();

        var jobs = new JobRepository(context);

        var service = new JobApplicationService(
            new JobApplicationRepository(context),
            jobs);

        var application = await service.CreateAsync(
            new CreateJobApplicationRequest(
                jobId,
                ApplicationStage.Applied));

        Assert.NotNull(application);

        var jobService = new JobService(
            jobs,
            new DuplicateDetectionService(jobs));

        await jobService.ArchiveAsync(jobId);

        var history =
            await service.GetHistoryAsync(application.Id);

        Assert.NotNull(history);

        Assert.Single(history);

        Assert.NotNull(
            await service.GetByIdAsync(application.Id));
    }

    [Fact]
    public async Task UpdateDetails_PersistsChanges()
    {
        using var database = new SqliteTestDatabase();

        var jobId = await SeedJobAsync(database);

        Guid applicationId;

        await using (var context = database.CreateContext())
        {
            var service = new JobApplicationService(
                new JobApplicationRepository(context),
                new JobRepository(context));

            var application = await service.CreateAsync(
                new CreateJobApplicationRequest(jobId));

            Assert.NotNull(application);

            applicationId = application.Id;

            await service.UpdateDetailsAsync(
                applicationId,
                new UpdateApplicationDetailsRequest(
                    "Prepare for interview.",
                    "Review SQL",
                    "Example Recruiter",
                    "recruiter@example.com"));
        }

        await using (var context = database.CreateContext())
        {
            var repository =
                new JobApplicationRepository(context);

            var application =
                await repository.GetByIdAsync(applicationId);

            Assert.NotNull(application);

            Assert.Equal(
                "Prepare for interview.",
                application.Notes);

            Assert.Equal(
                "Review SQL",
                application.NextAction);

            Assert.Equal(
                "Example Recruiter",
                application.ContactName);
        }
    }

    private static async Task<Guid> SeedJobAsync(
        SqliteTestDatabase database)
    {
        var job = new JobPosting(
            "Junior C# Developer",
            "Example Kft.",
            "Budapest",
            "ASP.NET Core developer",
            WorkArrangement.Hybrid);

        job.AddSource(
            new JobPostingSource(
                JobSourceType.Jooble,
                "https://example.com/jobs/123",
                "123"));

        await using var context = database.CreateContext();

        context.JobPostings.Add(job);

        await context.SaveChangesAsync();

        return job.Id;
    }
}
