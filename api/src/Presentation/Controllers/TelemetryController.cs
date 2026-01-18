using Application.DTO;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[AllowAnonymous]
[Route("api/telemetry")]
public class TelemetryController : ControllerBase
{
    private readonly ITelemetryService _service;


    public TelemetryController(ITelemetryService service)
    {
        _service = service;
    }


    [HttpPost]
    public async Task<IActionResult> ReceiveTelemetry([FromBody] TelemetryDto dto)
    {
        await _service.ProcessAsync(dto);
        return NoContent();
    }
}