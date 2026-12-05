
using JobHunter.Application.DTOs;
using JobHunter.Domain.Enums;

namespace JobHunter.Application.Interfaces;

public interface IJobApplicationService
{
    Task<JobApplicationDto?> CreateAsync(
        CreateJobApplicationRequest request,
        CancellationToken cancellationToken = default);

    Task<JobApplicationDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<JobApplicationDto?> GetByJobPostingIdAsync(
        Guid jobPostingId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<JobApplicationDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ApplicationStatusHistoryDto>?>
        GetHistoryAsync(
            Guid id,
            CancellationToken cancellationToken = default);

    Task<bool> ChangeStageAsync(
        Guid id,
        UpdateApplicationStageRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateDetailsAsync(
        Guid id,
        UpdateApplicationDetailsRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateDatesAsync(
        Guid id,
        UpdateApplicationDatesRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> ChangeLegacyStatusAsync(
        Guid jobPostingId,
        ApplicationStatus status,
        CancellationToken cancellationToken = default);
}
