using Infrastructure;

namespace Application;

public class TicketService(ITicketRepository repo) : ITicketService
{
    public async Task<IReadOnlyList<TicketDto>> GetByEventIdAsync(Guid eventId, CancellationToken ct)
    {
        var list = await repo.GetByEventIdAsync(eventId, ct);
        return list.Select(t => new TicketDto(
            t.Id, t.EventId, t.UserId, t.PurchaseDate, t.PriceInCents
        )).ToList();
    }

    public async Task<IReadOnlyList<TopByCountDto>> GetTop5ByCountAsync(CancellationToken ct)
    {
        var rows = await repo.GetTop5BySalesCountAsync(ct);
        return rows.Select(r => new TopByCountDto(r.EventId, r.Name, r.SalesCount)).ToList();
    }

    public async Task<IReadOnlyList<TopByRevenueDto>> GetTop5ByRevenueAsync(CancellationToken ct)
    {
        var rows = await repo.GetTop5ByRevenueAsync(ct);
        return rows.Select(r => new TopByRevenueDto(r.EventId, r.Name, r.RevenueCents)).ToList();
    }
}