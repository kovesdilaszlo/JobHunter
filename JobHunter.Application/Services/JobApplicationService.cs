
using JobHunter.Application.DTOs;
using JobHunter.Application.Exceptions;
using JobHunter.Application.Interfaces;
using JobHunter.Domain.Entities;
using JobHunter.Domain.Enums;

namespace JobHunter.Application.Services;

public sealed class JobApplicationService
    : IJobApplicationService
{
    private readonly IJobApplicationRepository _applications;

    private readonly IJobRepository _jobs;

    public JobApplicationService(
        IJobApplicationRepository applications,
        IJobRepository jobs)
    {
        _applications = applications
            ?? throw new ArgumentNullException(
                nameof(applications));

        _jobs = jobs
            ?? throw new ArgumentNullException(nameof(jobs));
    }

    public async Task<JobApplicationDto?> CreateAsync(
        CreateJobApplicationRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        ValidateId(request.JobPostingId);

        var job = await _jobs.GetByIdAsync(
            request.JobPostingId,
            cancellationToken);

        if (job is null)
            return null;

        var existing =
            await _applications.GetByJobPostingIdAsync(
                request.JobPostingId,
                cancellationToken);

        if (existing is not null)
        {
            throw new ApplicationAlreadyExistsException(
                request.JobPostingId);
        }

        var application = new JobApplication(
            job.Id,
            request.Notes);

        var history = application.ChangeStage(
            request.Stage,
            request.EventAt);

        await _applications.AddAsync(
            application,
            cancellationToken);

        if (history is not null)
        {
            await _applications.AddHistoryAsync(
                history,
                cancellationToken);
        }

        job.ChangeStatus(
            ApplicationStageMapper.ToLegacy(
                application.Stage));

        await _applications.SaveChangesAsync(
            cancellationToken);

        return MapToDto(application);
    }

    public async Task<JobApplicationDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        ValidateId(id);

        var application =
            await _applications.GetByIdAsync(
                id,
                cancellationToken);

        return application is null
            ? null
            : MapToDto(application);
    }

    public async Task<JobApplicationDto?> GetByJobPostingIdAsync(
        Guid jobPostingId,
        CancellationToken cancellationToken = default)
    {
        ValidateId(jobPostingId);

        var application =
            await _applications.GetByJobPostingIdAsync(
                jobPostingId,
                cancellationToken);

        return application is null
            ? null
            : MapToDto(application);
    }

    public async Task<IReadOnlyList<JobApplicationDto>>
        GetAllAsync(
            CancellationToken cancellationToken = default)
    {
        var applications =
            await _applications.GetAllAsync(
                cancellationToken);

        return applications
            .Select(MapToDto)
            .ToList();
    }

    public async Task<IReadOnlyList<ApplicationStatusHistoryDto>?>
        GetHistoryAsync(
            Guid id,
            CancellationToken cancellationToken = default)
    {
        ValidateId(id);

        var application =
            await _applications.GetByIdAsync(
                id,
                cancellationToken);

        if (application is null)
            return null;

        var history =
            await _applications.GetHistoryAsync(
                id,
                cancellationToken);

        return history
            .Select(x => new ApplicationStatusHistoryDto(
                x.Id,
                x.ApplicationId,
                x.FromStage,
                x.ToStage,
                x.ChangedAt,
                x.EventAt,
                x.Note))
            .ToList();
    }

    public async Task<bool> ChangeStageAsync(
        Guid id,
        UpdateApplicationStageRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        ValidateId(id);

        var application =
            await _applications.GetByIdAsync(
                id,
                cancellationToken);

        if (application is null)
            return false;

        var job =
            await _jobs.GetByIdAsync(
                application.JobPostingId,
                cancellationToken)
            ?? throw new InvalidOperationException(
                "The associated job posting was not found.");

        await ApplyStageAsync(
            application,
            job,
            request.Stage,
            request.EventAt,
            request.Note,
            cancellationToken);

        return true;
    }

    public async Task<bool> UpdateDetailsAsync(
        Guid id,
        UpdateApplicationDetailsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        ValidateId(id);

        var application =
            await _applications.GetByIdAsync(
                id,
                cancellationToken);

        if (application is null)
            return false;

        application.UpdateDetails(
            request.Notes,
            request.NextAction,
            request.ContactName,
            request.ContactEmail);

        await _applications.SaveChangesAsync(
            cancellationToken);

        return true;
    }

    public async Task<bool> UpdateDatesAsync(
        Guid id,
        UpdateApplicationDatesRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        ValidateId(id);

        var application =
            await _applications.GetByIdAsync(
                id,
                cancellationToken);

        if (application is null)
            return false;

        application.UpdateDates(
            request.AppliedAt,
            request.ResponseReceivedAt,
            request.InterviewScheduledAt,
            request.InterviewCompletedAt);

        await _applications.SaveChangesAsync(
            cancellationToken);

        return true;
    }

    public async Task<bool> ChangeLegacyStatusAsync(
        Guid jobPostingId,
        ApplicationStatus status,
        CancellationToken cancellationToken = default)
    {
        ValidateId(jobPostingId);

        if (!Enum.IsDefined(status))
        {
            throw new ArgumentOutOfRangeException(
                nameof(status));
        }

        var job = await _jobs.GetByIdAsync(
            jobPostingId,
            cancellationToken);

        if (job is null)
            return false;

        if (status == ApplicationStatus.Saved)
        {
            job.SetSaved(true);

            await _applications.SaveChangesAsync(
                cancellationToken);

            return true;
        }

        var application =
            await _applications.GetByJobPostingIdAsync(
                jobPostingId,
                cancellationToken);

        var stage =
            ApplicationStageMapper.FromLegacy(status);

        if (application is null)
        {
            if (stage == ApplicationStage.NotApplied)
            {
                job.ChangeStatus(ApplicationStatus.New);

                await _applications.SaveChangesAsync(
                    cancellationToken);

                return true;
            }

            application = new JobApplication(
                jobPostingId);

            await _applications.AddAsync(
                application,
                cancellationToken);
        }
        else if (
            ApplicationStageMapper.ToLegacy(
                application.Stage) == status)
        {
            // Do not replace a more precise stage with
            // its less precise legacy representation.
            return true;
        }

        await ApplyStageAsync(
            application,
            job,
            stage,
            null,
            null,
            cancellationToken);

        return true;
    }

    private async Task ApplyStageAsync(
        JobApplication application,
        JobPosting job,
        ApplicationStage stage,
        DateTimeOffset? eventAt,
        string? note,
        CancellationToken cancellationToken)
    {
        var history =
            application.ChangeStage(
                stage,
                eventAt,
                note);

        if (history is not null)
        {
            await _applications.AddHistoryAsync(
                history,
                cancellationToken);
        }

        job.ChangeStatus(
            ApplicationStageMapper.ToLegacy(
                application.Stage));

        // Both repositories share the same scoped DbContext.
        await _applications.SaveChangesAsync(
            cancellationToken);
    }

    private static JobApplicationDto MapToDto(
        JobApplication application)
    {
        return new JobApplicationDto(
            application.Id,
            application.JobPostingId,
            application.Stage,
            application.AppliedAt,
            application.ResponseReceivedAt,
            application.InterviewScheduledAt,
            application.InterviewCompletedAt,
            application.Notes,
            application.NextAction,
            application.ContactName,
            application.ContactEmail,
            application.LastUpdatedAt);
    }

    private static void ValidateId(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException(
                "A valid ID is required.",
                nameof(id));
        }
    }
}
