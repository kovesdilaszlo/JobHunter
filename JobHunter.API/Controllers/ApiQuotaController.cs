
using JobHunter.Application.Interfaces;
using JobHunter.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace JobHunter.API.Controllers;

[ApiController]
[Route("api/quota")]
public sealed class ApiQuotaController
    : ControllerBase
{
    private readonly IApiQuotaService _quotaService;

    public ApiQuotaController(
        IApiQuotaService quotaService)
    {
        _quotaService = quotaService;
    }

    [HttpGet("jooble")]
    public async Task<IActionResult> GetJoobleQuota(
        CancellationToken cancellationToken)
    {
        var quota = await _quotaService.GetQuotaAsync(
            JobSourceType.Jooble,
            cancellationToken);

        return Ok(quota);
    }
}
