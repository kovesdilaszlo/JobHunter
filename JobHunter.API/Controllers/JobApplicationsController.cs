
using JobHunter.Application.DTOs;
using JobHunter.Application.Exceptions;
using JobHunter.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JobHunter.API.Controllers;

[ApiController]
[Route("api/applications")]
public sealed class JobApplicationsController
    : ControllerBase
{
    private readonly IJobApplicationService _service;

    public JobApplicationsController(
        IJobApplicationService service)
    {
        _service = service
            ?? throw new ArgumentNullException(nameof(service));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        return Ok(
            await _service.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var application =
            await _service.GetByIdAsync(
                id,
                cancellationToken);

        if (application is null)
            return NotFound();

        return Ok(application);
    }

    [HttpGet("job/{jobPostingId:guid}")]
    public async Task<IActionResult> GetByJobPostingId(
        Guid jobPostingId,
        CancellationToken cancellationToken)
    {
        var application =
            await _service.GetByJobPostingIdAsync(
                jobPostingId,
                cancellationToken);

        if (application is null)
            return NotFound();

        return Ok(application);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateJobApplicationRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var application =
                await _service.CreateAsync(
                    request,
                    cancellationToken);

            if (application is null)
                return NotFound();

            return CreatedAtAction(
                nameof(GetById),
                new { id = application.Id },
                application);
        }
        catch (ApplicationAlreadyExistsException)
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "An application already exists."
            });
        }
    }

    [HttpPatch("{id:guid}/stage")]
    public async Task<IActionResult> ChangeStage(
        Guid id,
        [FromBody] UpdateApplicationStageRequest request,
        CancellationToken cancellationToken)
    {
        var updated =
            await _service.ChangeStageAsync(
                id,
                request,
                cancellationToken);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    [HttpPatch("{id:guid}/details")]
    public async Task<IActionResult> UpdateDetails(
        Guid id,
        [FromBody] UpdateApplicationDetailsRequest request,
        CancellationToken cancellationToken)
    {
        var updated =
            await _service.UpdateDetailsAsync(
                id,
                request,
                cancellationToken);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    [HttpPatch("{id:guid}/dates")]
    public async Task<IActionResult> UpdateDates(
        Guid id,
        [FromBody] UpdateApplicationDatesRequest request,
        CancellationToken cancellationToken)
    {
        var updated =
            await _service.UpdateDatesAsync(
                id,
                request,
                cancellationToken);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    [HttpGet("{id:guid}/history")]
    public async Task<IActionResult> GetHistory(
        Guid id,
        CancellationToken cancellationToken)
    {
        var history =
            await _service.GetHistoryAsync(
                id,
                cancellationToken);

        if (history is null)
            return NotFound();

        return Ok(history);
    }
}
