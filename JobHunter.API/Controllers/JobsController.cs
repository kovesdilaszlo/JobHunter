
using JobHunter.Application.DTOs;
using JobHunter.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JobHunter.API.Controllers;

[ApiController]
[Route("api/jobs")]
public sealed class JobsController : ControllerBase
{
    private readonly IJobService _jobService;

    public JobsController(IJobService jobService)
    {
        _jobService = jobService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var jobs = await _jobService.GetAllAsync(
            cancellationToken);

        return Ok(jobs);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var job = await _jobService.GetByIdAsync(
            id,
            cancellationToken);

        return job is null
            ? NotFound()
            : Ok(job);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateJobRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _jobService.CreateAsync(
            request,
            cancellationToken);

        if (!result.WasCreated)
        {
            return Ok(result);
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Job.Id },
            result);
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(
        Guid id,
        UpdateJobStatusRequest request,
        CancellationToken cancellationToken)
    {
        var updated =
            await _jobService.ChangeStatusAsync(
                id,
                request.Status,
                cancellationToken);

        return updated
            ? NoContent()
            : NotFound();
    }

    [HttpPatch("{id:guid}/archive")]
    public async Task<IActionResult> Archive(
        Guid id,
        CancellationToken cancellationToken)
    {
        var updated = await _jobService.ArchiveAsync(
            id,
            cancellationToken);

        return updated
            ? NoContent()
            : NotFound();
    }

    [HttpPatch("{id:guid}/restore")]
    public async Task<IActionResult> Restore(
        Guid id,
        CancellationToken cancellationToken)
    {
        var updated = await _jobService.RestoreAsync(
            id,
            cancellationToken);

        return updated
            ? NoContent()
            : NotFound();
    }
}
