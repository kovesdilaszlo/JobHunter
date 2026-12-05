
using JobHunter.Application.Interfaces;
using JobHunter.Domain.Entities;
using JobHunter.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace JobHunter.Infrastructure.Repositories;

public sealed class JobApplicationRepository
    : IJobApplicationRepository
{
    private readonly JobHunterDbContext _context;

    public JobApplicationRepository(
        JobHunterDbContext context)
    {
        _context = context
            ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<JobApplication?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.JobApplications
            .SingleOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }

    public async Task<JobApplication?> GetByJobPostingIdAsync(
        Guid jobPostingId,
        CancellationToken cancellationToken = default)
    {
        return await _context.JobApplications
            .SingleOrDefaultAsync(
                x => x.JobPostingId == jobPostingId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<JobApplication>>
        GetAllAsync(
            CancellationToken cancellationToken = default)
    {
        return await _context.JobApplications
            .AsNoTracking()
            .OrderByDescending(x => x.LastUpdatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ApplicationStatusHistory>>
        GetHistoryAsync(
            Guid applicationId,
            CancellationToken cancellationToken = default)
    {
        return await _context.ApplicationStatusHistories
            .AsNoTracking()
            .Where(x => x.ApplicationId == applicationId)
            .OrderByDescending(x => x.ChangedAt)
            .ThenByDescending(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        JobApplication application,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(application);

        await _context.JobApplications.AddAsync(
            application,
            cancellationToken);
    }

    public async Task AddHistoryAsync(
        ApplicationStatusHistory history,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(history);

        await _context.ApplicationStatusHistories.AddAsync(
            history,
            cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(
            cancellationToken);
    }
}
