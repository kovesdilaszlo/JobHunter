using JobHunter.Application.DTOs;
using JobHunter.Application.Exceptions;
using JobHunter.Application.Interfaces;
using JobHunter.Domain.Entities;

namespace JobHunter.Application.Services;

public sealed class ProfessionalProfileService(IProfessionalProfileRepository repository)
    : IProfessionalProfileService
{
    public async Task<ProfessionalProfileDto?> GetAsync(CancellationToken cancellationToken = default)
    {
        var profile = await repository.GetAsync(cancellationToken);
        return profile is null ? null : Map(profile);
    }

    public async Task<ProfessionalProfileDto> SaveAsync(SaveProfessionalProfileRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var profile = await repository.GetAsync(cancellationToken);
        var creating = profile is null;
        if (creating)
        {
            if (request.Version.HasValue) throw new ProfileConflictException();
            profile = new ProfessionalProfile(request.Identity, request.Entries);
            await repository.AddAsync(profile, cancellationToken);
        }
        else
        {
            if (profile!.Version != request.Version) throw new ProfileConflictException();
            profile.Update(request.Identity, request.Entries);
        }
        await repository.SaveChangesAsync(creating, cancellationToken);
        return Map(profile!);
    }

    public async Task<bool> DeleteAsync(Guid version, CancellationToken cancellationToken = default)
    {
        if (version == Guid.Empty) throw new ArgumentException("ProfileInvalidVersion");
        var profile = await repository.GetAsync(cancellationToken);
        if (profile is null) return false;
        if (profile.Version != version) throw new ProfileConflictException();
        repository.Remove(profile);
        await repository.SaveChangesAsync(false, cancellationToken);
        return true;
    }

    private static ProfessionalProfileDto Map(ProfessionalProfile profile) => new(
        profile.Version, profile.GetIdentity(),
        profile.Entries.OrderBy(x => x.SortOrder).ThenBy(x => x.Id)
            .Select(x => x.ToData()).ToArray(), profile.UpdatedAt);
}
