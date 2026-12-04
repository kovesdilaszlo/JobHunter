
using JobHunter.Application.DTOs;
using JobHunter.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JobHunter.API.Controllers;

[ApiController]
[Route("api/jobs")]
public sealed class JobInteractionsController
    : ControllerBase
{
    private readonly IJobInteractionService _service;

    public JobInteractionsController(
        IJobInteractionService service)
    {
        _service = service
            ?? throw new ArgumentNullException(
                nameof(service));
    }

    [HttpPatch("{id:guid}/viewed")]
    public async Task<IActionResult> SetViewed(
        Guid id,
        [FromBody] UpdateJobViewedRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await _service.SetViewedAsync(
            id,
            request.IsViewed,
            cancellationToken);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    [HttpPatch("{id:guid}/saved")]
    public async Task<IActionResult> SetSaved(
        Guid id,
        [FromBody] UpdateJobSavedRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await _service.SetSavedAsync(
            id,
            request.IsSaved,
            cancellationToken);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    [HttpPatch("{id:guid}/ignored")]
    public async Task<IActionResult> SetIgnored(
        Guid id,
        [FromBody] UpdateJobIgnoredRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await _service.SetIgnoredAsync(
            id,
            request.IsIgnored,
            cancellationToken);

        if (!updated)
            return NotFound();

        return NoContent();
    }
}
