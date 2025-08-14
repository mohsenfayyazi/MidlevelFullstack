namespace Application;

public interface ITicketService
{
    Task<IReadOnlyList<TicketDto>> GetByEventIdAsync(Guid eventId, CancellationToken ct);
    Task<IReadOnlyList<TopByCountDto>> GetTop5ByCountAsync(CancellationToken ct);
    Task<IReadOnlyList<TopByRevenueDto>> GetTop5ByRevenueAsync(CancellationToken ct);
}