using Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Api.Controllers;

[ApiController]
[Route("api")]
public class SalesController(ITicketService svc, ILogger<SalesController> log) : ControllerBase
{
    [HttpGet("events/{eventId:guid}/tickets")]
    public async Task<IActionResult> GetTickets(Guid eventId, CancellationToken ct)
    {
        log.LogInformation("GetTickets called with eventId={EventId}", eventId);
        var tickets = await svc.GetByEventIdAsync(eventId, ct);
        log.LogInformation("GetTickets returning {Count} tickets for eventId={EventId}", tickets.Count, eventId);
        return Ok(tickets);
    }

    [HttpGet("sales/top5/count")]
    public async Task<IActionResult> TopByCount(CancellationToken ct) =>
        Ok(await svc.GetTop5ByCountAsync(ct));

    [HttpGet("sales/top5/revenue")]
    public async Task<IActionResult> TopByRevenue(CancellationToken ct) =>
        Ok(await svc.GetTop5ByRevenueAsync(ct));
}