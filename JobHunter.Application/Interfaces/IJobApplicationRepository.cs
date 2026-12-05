
using JobHunter.Domain.Entities;

namespace JobHunter.Application.Interfaces;

public interface IJobApplicationRepository
{
    Task<JobApplication?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<JobApplication?> GetByJobPostingIdAsync(
        Guid jobPostingId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<JobApplication>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ApplicationStatusHistory>>
        GetHistoryAsync(
            Guid applicationId,
            CancellationToken cancellationToken = default);

    Task AddAsync(
        JobApplication application,
        CancellationToken cancellationToken = default);

    Task AddHistoryAsync(
        ApplicationStatusHistory history,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
