using Domain;

namespace Infrastructure;

public interface IEventRepository
{
    Task<IReadOnlyList<EventMap>> GetUpcomingAsync(DateTime nowUtc, TimeSpan window, CancellationToken ct);
    Task<EventMap?> GetByIdAsync(int id, CancellationToken ct);
}