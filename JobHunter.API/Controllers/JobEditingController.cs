
using JobHunter.Application.DTOs;
using JobHunter.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JobHunter.API.Controllers;

[ApiController]
[Route("api/jobs")]
public sealed class JobEditingController
    : ControllerBase
{
    private readonly IJobEditingService _service;

    public JobEditingController(
        IJobEditingService service)
    {
        _service = service
            ?? throw new ArgumentNullException(
                nameof(service));
    }

    [HttpPut("{id:guid}/details")]
    public async Task<IActionResult> UpdateDetails(
        Guid id,
        [FromBody] UpdateJobDetailsRequest request,
        CancellationToken cancellationToken)
    {
        var updated =
            await _service.UpdateDetailsAsync(
                id,
                request,
                cancellationToken);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPost("import-url")]
    public async Task<IActionResult> ImportManual(
        [FromBody] ManualJobImportRequest request,
        CancellationToken cancellationToken)
    {
        var result =
            await _service.ImportManualAsync(
                request,
                cancellationToken);

        if (!result.WasCreated)
        {
            return Ok(result);
        }

        return CreatedAtAction(
            nameof(JobsController.GetById),
            "Jobs",
            new { id = result.Job.Id },
            result);
    }
}
