using Application;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController(IEventService svc) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetUpcoming([FromQuery] int windowDays = 30, CancellationToken ct = default)
    {
        try
        {
            var data = await svc.GetUpcomingAsync(windowDays, ct);
            return Ok(data);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return Problem(statusCode: 400, title: ex.Message);
        }
    }
}