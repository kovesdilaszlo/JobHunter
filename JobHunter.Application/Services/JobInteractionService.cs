
using JobHunter.Application.Interfaces;
using JobHunter.Domain.Entities;

namespace JobHunter.Application.Services;

public sealed class JobInteractionService
    : IJobInteractionService
{
    private readonly IJobRepository _repository;

    public JobInteractionService(
        IJobRepository repository)
    {
        _repository = repository
            ?? throw new ArgumentNullException(
                nameof(repository));
    }

    public Task<bool> SetViewedAsync(
        Guid jobId,
        bool isViewed,
        CancellationToken cancellationToken = default)
    {
        return UpdateAsync(
            jobId,
            job =>
            {
                if (isViewed)
                {
                    job.MarkAsViewed();
                }
                else
                {
                    job.MarkAsUnread();
                }
            },
            cancellationToken);
    }

    public Task<bool> SetSavedAsync(
        Guid jobId,
        bool isSaved,
        CancellationToken cancellationToken = default)
    {
        return UpdateAsync(
            jobId,
            job => job.SetSaved(isSaved),
            cancellationToken);
    }

    public Task<bool> SetIgnoredAsync(
        Guid jobId,
        bool isIgnored,
        CancellationToken cancellationToken = default)
    {
        return UpdateAsync(
            jobId,
            job => job.SetIgnored(isIgnored),
            cancellationToken);
    }

    private async Task<bool> UpdateAsync(
        Guid jobId,
        Action<JobPosting> update,
        CancellationToken cancellationToken)
    {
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

        update(job);

        await _repository.SaveChangesAsync(
            cancellationToken);

        return true;
    }
}
