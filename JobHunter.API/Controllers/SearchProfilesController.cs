
using JobHunter.Application.DTOs;
using JobHunter.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JobHunter.API.Controllers;

[ApiController]
[Route("api/search-profiles")]
public sealed class SearchProfilesController
    : ControllerBase
{
    private readonly IJobSearchProfileService _service;

    public SearchProfilesController(
        IJobSearchProfileService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var profiles = await _service.GetAllAsync(
            cancellationToken);

        return Ok(profiles);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var profile = await _service.GetByIdAsync(
            id,
            cancellationToken);

        return profile is null
            ? NotFound()
            : Ok(profile);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateSearchProfileRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.CreateAsync(
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateSearchProfileRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await _service.UpdateAsync(
            id,
            request,
            cancellationToken);

        return updated
            ? NoContent()
            : NotFound();
    }

    [HttpPatch("{id:guid}/enable")]
    public async Task<IActionResult> Enable(
        Guid id,
        CancellationToken cancellationToken)
    {
        var updated = await _service.EnableAsync(
            id,
            cancellationToken);

        return updated
            ? NoContent()
            : NotFound();
    }

    [HttpPatch("{id:guid}/disable")]
    public async Task<IActionResult> Disable(
        Guid id,
        CancellationToken cancellationToken)
    {
        var updated = await _service.DisableAsync(
            id,
            cancellationToken);

        return updated
            ? NoContent()
            : NotFound();
    }
}
