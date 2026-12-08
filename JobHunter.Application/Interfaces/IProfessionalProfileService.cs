using JobHunter.Application.DTOs;

namespace JobHunter.Application.Interfaces;

public interface IProfessionalProfileService
{
    Task<ProfessionalProfileDto?> GetAsync(CancellationToken cancellationToken = default);
    Task<ProfessionalProfileDto> SaveAsync(SaveProfessionalProfileRequest request,
        CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid version, CancellationToken cancellationToken = default);
}
