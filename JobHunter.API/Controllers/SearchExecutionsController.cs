
using JobHunter.Application.DTOs;
using JobHunter.Application.Exceptions;
using JobHunter.Application.Interfaces;
using JobHunter.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace JobHunter.API.Controllers;

[ApiController]
[Route("api/search-executions")]
public sealed class SearchExecutionsController
    : ControllerBase
{
    private readonly ISearchExecutionService _service;

    public SearchExecutionsController(
        ISearchExecutionService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetRecent(
        CancellationToken cancellationToken,
        [FromQuery] int count = 50)
    {
        var executions =
            await _service.GetRecentAsync(
                count,
                cancellationToken);

        return Ok(executions);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var execution = await _service.GetByIdAsync(
            id,
            cancellationToken);

        return execution is null
            ? NotFound()
            : Ok(execution);
    }

    [HttpPost]
    public async Task<IActionResult> Execute(
        StartSearchRequest request,
        CancellationToken cancellationToken)
    {
        if (request.SourceType != JobSourceType.Jooble)
        {
            return BadRequest(new
            {
                Message =
                    "Only Jooble search is supported."
            });
        }

        try
        {
            var manualRequest = request with
            {
                TriggerType =
                    SearchTriggerType.Manual
            };

            var result = await _service.ExecuteAsync(
                manualRequest,
                cancellationToken);

            return Ok(result);
        }
        catch (ApiQuotaExceededException)
        {
            return StatusCode(429, new
            {
                Message =
                    "The daily API quota is exhausted."
            });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new
            {
                Message =
                    "Search profile was not found."
            });
        }
    }
}
