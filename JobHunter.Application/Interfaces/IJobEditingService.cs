
using JobHunter.Application.DTOs;

namespace JobHunter.Application.Interfaces;

public interface IJobEditingService
{
    Task<bool> UpdateDetailsAsync(
        Guid jobId,
        UpdateJobDetailsRequest request,
        CancellationToken cancellationToken = default);

    Task<CreateJobResult> ImportManualAsync(
        ManualJobImportRequest request,
        CancellationToken cancellationToken = default);
}
