
namespace JobHunter.Application.Interfaces;

public interface IJobInteractionService
{
    Task<bool> SetViewedAsync(
        Guid jobId,
        bool isViewed,
        CancellationToken cancellationToken = default);

    Task<bool> SetSavedAsync(
        Guid jobId,
        bool isSaved,
        CancellationToken cancellationToken = default);

    Task<bool> SetIgnoredAsync(
        Guid jobId,
        bool isIgnored,
        CancellationToken cancellationToken = default);
}
