
using JobHunter.Application.DTOs;
using JobHunter.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JobHunter.API.Controllers;

[ApiController]
[Route("api/jobs")]
public sealed class JobsController : ControllerBase
{
    private readonly IJobService _jobService;

    private readonly IJobApplicationService
        _applicationService;

    public JobsController(
        IJobService jobService,
        IJobApplicationService applicationService)
    {
        _jobService = jobService
            ?? throw new ArgumentNullException(
                nameof(jobService));

        _applicationService = applicationService
            ?? throw new ArgumentNullException(
                nameof(applicationService));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        return Ok(
            await _jobService.GetAllAsync(
                cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var job =
            await _jobService.GetByIdAsync(
                id,
                cancellationToken);

        if (job is null)
            return NotFound();

        return Ok(job);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateJobRequest request,
        CancellationToken cancellationToken)
    {
        var result =
            await _jobService.CreateAsync(
                request,
                cancellationToken);

        if (!result.WasCreated)
            return Ok(result);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Job.Id },
            result);
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> ChangeStatus(
        Guid id,
        [FromBody] UpdateJobStatusRequest request,
        CancellationToken cancellationToken)
    {
        var updated =
            await _applicationService
                .ChangeLegacyStatusAsync(
                    id,
                    request.Status,
                    cancellationToken);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    [HttpPatch("{id:guid}/archive")]
    public async Task<IActionResult> Archive(
        Guid id,
        CancellationToken cancellationToken)
    {
        var updated =
            await _jobService.ArchiveAsync(
                id,
                cancellationToken);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    [HttpPatch("{id:guid}/restore")]
    public async Task<IActionResult> Restore(
        Guid id,
        CancellationToken cancellationToken)
    {
        var updated =
            await _jobService.RestoreAsync(
                id,
                cancellationToken);

        if (!updated)
            return NotFound();

        return NoContent();
    }
}
