using System.Text.Json;
using JobHunter.Application.DTOs;
using JobHunter.Application.Exceptions;
using JobHunter.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JobHunter.API.Controllers;

[ApiController]
[Route("api/professional-profile")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class ProfessionalProfileController(IProfessionalProfileService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ProfessionalProfileDto>> Get(CancellationToken cancellationToken)
    {
        var profile = await service.GetAsync(cancellationToken);
        if (profile is null) return NotFound();
        return Ok(profile);
    }

    [HttpPut]
    public async Task<ActionResult<ProfessionalProfileDto>> Save(
        SaveProfessionalProfileRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var profile = await service.SaveAsync(request, cancellationToken);
            return Ok(profile);
        }
        catch (ProfileConflictException) { return Conflict(new { code = "ProfileConflict" }); }
        catch (ArgumentException ex) { return BadRequest(new { code = ex.Message }); }
    }

    [HttpDelete]
    public async Task<IActionResult> Delete([FromQuery] Guid version, CancellationToken cancellationToken)
    {
        try
        {
            return await service.DeleteAsync(version, cancellationToken) ? NoContent() : NotFound();
        }
        catch (ProfileConflictException) { return Conflict(new { code = "ProfileConflict" }); }
        catch (ArgumentException ex) { return BadRequest(new { code = ex.Message }); }
    }

    [HttpGet("export")]
    public async Task<IActionResult> Export(CancellationToken cancellationToken)
    {
        var profile = await service.GetAsync(cancellationToken);
        if (profile is null) return NotFound();
        var json = JsonSerializer.SerializeToUtf8Bytes(profile,
            new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = true });
        return File(json, "application/json", "jobhunter-professional-profile.json");
    }
}
