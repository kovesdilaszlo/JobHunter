using JobHunter.Application.Exceptions;
using JobHunter.Application.Interfaces;
using JobHunter.Domain.Entities;
using JobHunter.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace JobHunter.Infrastructure.Repositories;

public sealed class ProfessionalProfileRepository(JobHunterDbContext context)
    : IProfessionalProfileRepository
{
    public Task<ProfessionalProfile?> GetAsync(CancellationToken cancellationToken = default)
        => context.ProfessionalProfiles.Include(x => x.Entries)
            .SingleOrDefaultAsync(x => x.Id == ProfessionalProfile.LocalProfileId, cancellationToken);

    public async Task AddAsync(ProfessionalProfile profile, CancellationToken cancellationToken = default)
        => await context.ProfessionalProfiles.AddAsync(profile, cancellationToken);

    public void Remove(ProfessionalProfile profile) => context.ProfessionalProfiles.Remove(profile);

    public async Task SaveChangesAsync(bool creating = false, CancellationToken cancellationToken = default)
    {
        try { await context.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateConcurrencyException ex) { throw new ProfileConflictException(ex); }
        catch (DbUpdateException ex) when (creating &&
            ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            throw new ProfileConflictException(ex);
        }
    }
}
