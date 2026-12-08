using JobHunter.Domain.Entities;

namespace JobHunter.Application.Interfaces;

public interface IProfessionalProfileRepository
{
    Task<ProfessionalProfile?> GetAsync(CancellationToken cancellationToken = default);
    Task AddAsync(ProfessionalProfile profile, CancellationToken cancellationToken = default);
    void Remove(ProfessionalProfile profile);
    Task SaveChangesAsync(bool creating = false, CancellationToken cancellationToken = default);
}
