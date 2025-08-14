namespace Infrastructure;

public class TopByCountRow
{
    public Guid EventId { get; set; }
    public string Name { get; set; } = "";
    public long SalesCount { get; set; }
}

public class TopByRevenueRow
{
    public Guid EventId { get; set; }
    public string Name { get; set; } = "";
    public long RevenueCents { get; set; }
}

public interface ITicketRepository
{
    Task<IReadOnlyList<TicketSaleMap>> GetByEventIdAsync(Guid eventId, CancellationToken ct);
    Task<IReadOnlyList<TopByCountRow>> GetTop5BySalesCountAsync(CancellationToken ct);
    Task<IReadOnlyList<TopByRevenueRow>> GetTop5ByRevenueAsync(CancellationToken ct);
}