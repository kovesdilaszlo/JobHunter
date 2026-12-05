
using JobHunter.Application.DTOs;
using JobHunter.Application.Interfaces;
using JobHunter.Domain.Entities;
using JobHunter.Domain.Enums;

namespace JobHunter.Application.Services;

public sealed class JobEditingService
    : IJobEditingService
{
    private readonly IJobRepository _repository;

    private readonly IJobService _jobService;

    private readonly IJobImportLock _importLock;

    public JobEditingService(
        IJobRepository repository,
        IJobService jobService,
        IJobImportLock importLock)
    {
        _repository = repository
            ?? throw new ArgumentNullException(
                nameof(repository));

        _jobService = jobService
            ?? throw new ArgumentNullException(
                nameof(jobService));

        _importLock = importLock
            ?? throw new ArgumentNullException(
                nameof(importLock));
    }

    public async Task<bool> UpdateDetailsAsync(
        Guid jobId,
        UpdateJobDetailsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (jobId == Guid.Empty)
        {
            throw new ArgumentException(
                "A valid job ID is required.",
                nameof(jobId));
        }

        cancellationToken.ThrowIfCancellationRequested();

        var job = await _repository.GetByIdAsync(
            jobId,
            cancellationToken);

        if (job is null)
        {
            return false;
        }

        job.UpdateDetails(
            request.Title,
            request.Company,
            request.Location,
            request.Description,
            request.WorkArrangement);

        await _repository.SaveChangesAsync(
            cancellationToken);

        return true;
    }

    public async Task<CreateJobResult> ImportManualAsync(
        ManualJobImportRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var sourceUrl = ValidateUrl(request.SourceUrl);

        var source = new JobPostingSource(
            JobSourceType.Manual,
            sourceUrl);

        if (source.OriginalUrl.Length > 2048 ||
            source.NormalizedUrl.Length > 2048)
        {
            throw new ArgumentException(
                "The source URL cannot exceed 2048 characters.",
                nameof(request.SourceUrl));
        }

        var createRequest = new CreateJobRequest(
            request.Title,
            request.Company,
            request.Location,
            request.Description,
            request.WorkArrangement,
            JobSourceType.Manual,
            sourceUrl);

        using var importLock =
            await _importLock.AcquireAsync(
                cancellationToken);

        return await _jobService.CreateAsync(
            createRequest,
            cancellationToken);
    }

    private static string ValidateUrl(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(
                "Source URL is required.",
                nameof(value));
        }

        var url = value.Trim();

        if (!Uri.TryCreate(
                url,
                UriKind.Absolute,
                out var uri))
        {
            throw new ArgumentException(
                "A valid absolute URL is required.",
                nameof(value));
        }

        if (uri.Scheme != Uri.UriSchemeHttp &&
            uri.Scheme != Uri.UriSchemeHttps)
        {
            throw new ArgumentException(
                "Only HTTP and HTTPS URLs are allowed.",
                nameof(value));
        }

        if (string.IsNullOrWhiteSpace(uri.Host) ||
            !string.IsNullOrEmpty(uri.UserInfo))
        {
            throw new ArgumentException(
                "Invalid source URL.",
                nameof(value));
        }

        if (url.Length > 2048)
        {
            throw new ArgumentException(
                "The source URL cannot exceed 2048 characters.",
                nameof(value));
        }

        return url;
    }
}
