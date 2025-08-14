namespace Infrastructure;

public class EventRepository(ISessionFactoryProvider provider) : IEventRepository
{
    public async Task<IReadOnlyList<EventMap>> GetUpcomingAsync(DateTime nowUtc, TimeSpan window, CancellationToken ct)
    {
        using var s = provider.SessionFactory.OpenSession();
        var end = nowUtc.Add(window);
        var list = await s.QueryOver<EventMap>()
            .Where(e => e.StartsOn >= nowUtc && e.StartsOn <= end)
            .OrderBy(e => e.StartsOn).Asc
            .ListAsync(ct);
        return (IReadOnlyList<EventMap>)list;
    }

    public async Task<EventMap?> GetByIdAsync(int id, CancellationToken ct)
    {
        using var s = provider.SessionFactory.OpenSession();
        return await s.GetAsync<EventMap>(id, ct);
    }
}