
using JobHunter.Application.DTOs;
using JobHunter.Application.Interfaces;
using JobHunter.Domain.Entities;
using JobHunter.Domain.Enums;

namespace JobHunter.Application.Services;

public sealed class JobService : IJobService
{
    private readonly IJobRepository _repository;

    private readonly IDuplicateDetectionService
        _duplicateDetectionService;

    public JobService(
        IJobRepository repository,
        IDuplicateDetectionService duplicateService)
    {
        _repository = repository
            ?? throw new ArgumentNullException(
                nameof(repository));

        _duplicateDetectionService =
            duplicateService
            ?? throw new ArgumentNullException(
                nameof(duplicateService));
    }

    public async Task<CreateJobResult> CreateAsync(
        CreateJobRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var newJob = new JobPosting(
            request.Title,
            request.Company,
            request.Location,
            request.Description,
            request.WorkArrangement);

        var newSource = new JobPostingSource(
            request.SourceType,
            request.SourceUrl,
            request.ExternalId);

        var duplicateRequest =
            new DuplicateCheckRequest(
                request.SourceType,
                request.ExternalId,
                request.SourceUrl,
                newJob.Title,
                newJob.Company,
                newJob.Location);

        var duplicateResult =
            await _duplicateDetectionService.CheckAsync(
                duplicateRequest,
                cancellationToken);

        if (duplicateResult.IsConfirmedDuplicate)
        {
            if (!duplicateResult.ExistingJobId.HasValue)
            {
                throw new InvalidOperationException(
                    "Duplicate result has no existing job ID.");
            }

            var existingJob =
                await _repository.GetByIdAsync(
                    duplicateResult.ExistingJobId.Value,
                    cancellationToken);

            if (existingJob is null)
            {
                throw new InvalidOperationException(
                    "The matching job could not be found.");
            }

            var alreadyLinked = existingJob.Sources.Any(source =>
                source.SourceType == newSource.SourceType &&
                (
                    source.NormalizedUrl ==
                        newSource.NormalizedUrl ||

                    (
                        !string.IsNullOrWhiteSpace(
                            newSource.ExternalId) &&

                        source.ExternalId ==
                            newSource.ExternalId
                    )
                ));

            if (!alreadyLinked)
            {
                existingJob.AddSource(newSource);

                await _repository.SaveChangesAsync(
                    cancellationToken);
            }

            return new CreateJobResult(
                MapToDto(existingJob),
                false,
                !alreadyLinked,
                duplicateResult.MatchType,
                null);
        }

        newJob.AddSource(newSource);

        await _repository.AddAsync(
            newJob,
            cancellationToken);

        await _repository.SaveChangesAsync(
            cancellationToken);

        return new CreateJobResult(
            MapToDto(newJob),
            true,
            true,
            duplicateResult.MatchType,
            duplicateResult.IsPossibleDuplicate
                ? duplicateResult.ExistingJobId
                : null);
    }

    public async Task<JobDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        ValidateId(id);

        var job = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        return job is null
            ? null
            : MapToDto(job);
    }

    public async Task<IReadOnlyList<JobDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var jobs = await _repository.GetAllAsync(
            cancellationToken);

        return jobs
            .Select(MapToDto)
            .ToList();
    }

    public async Task<bool> ChangeStatusAsync(
        Guid id,
        ApplicationStatus status,
        CancellationToken cancellationToken = default)
    {
        ValidateId(id);

        var job = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        if (job is null)
            return false;

        job.ChangeStatus(status);

        await _repository.SaveChangesAsync(
            cancellationToken);

        return true;
    }

    public async Task<bool> ArchiveAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        ValidateId(id);

        var job = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        if (job is null)
            return false;

        job.Archive();

        await _repository.SaveChangesAsync(
            cancellationToken);

        return true;
    }

    public async Task<bool> RestoreAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        ValidateId(id);

        var job = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        if (job is null)
            return false;

        job.Restore();

        await _repository.SaveChangesAsync(
            cancellationToken);

        return true;
    }

    private static void ValidateId(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException(
                "A valid job ID is required.",
                nameof(id));
        }
    }

    private static JobDto MapToDto(JobPosting job)
    {
        var sources = job.Sources
            .Select(source => new JobSourceDto(
                source.Id,
                source.SourceType,
                source.OriginalUrl,
                source.ExternalId))
            .ToList();

        return new JobDto(
            job.Id,
            job.Title,
            job.Company,
            job.Location,
            job.Description,
            job.WorkArrangement,
            job.Status,
            job.DiscoveredAt,
            job.IsArchived,
            sources,
            job.IsViewed,
            job.FirstViewedAt,
            job.LastViewedAt,
            job.IsSaved,
            job.IsIgnored);
    }
}
