using NHibernate.Linq;

namespace Infrastructure;

public class TicketRepository(ISessionFactoryProvider provider) : ITicketRepository
{
    public async Task<IReadOnlyList<TicketSaleMap>> GetByEventIdAsync(Guid eventId, CancellationToken ct)
    {
        using var s = provider.SessionFactory.OpenSession();

        const string sql = """
                                SELECT {ts.*}
                                FROM TicketSales ts
                                WHERE ts.EventId = :eid
                                ORDER BY ts.PurchaseDate DESC
                            """;

        var rows = await s.CreateSQLQuery(sql)
                          .AddEntity("ts", typeof(TicketSaleMap))
                          .SetParameter("eid", eventId.ToString())
                          .ListAsync(ct);
        return rows.Cast<TicketSaleMap>().ToList();
    }




    public async Task<IReadOnlyList<TopByCountRow>> GetTop5BySalesCountAsync(CancellationToken ct)
    {
        using var s = provider.SessionFactory.OpenSession();

        var query =
            from ts in s.Query<TicketSaleMap>()
            join e in s.Query<EventMap>() on ts.EventId equals e.Id
            group ts by new { e.Id, e.Name } into g
            orderby g.LongCount() descending
            select new TopByCountRow
            {
                EventId = g.Key.Id,
                Name = g.Key.Name,
                SalesCount = g.LongCount()
            };

        return await query.Take(5).ToListAsync(ct); // or .ToList() if your NH version isn’t async
    }

    public async Task<IReadOnlyList<TopByRevenueRow>> GetTop5ByRevenueAsync(CancellationToken ct)
    {
        using var s = provider.SessionFactory.OpenSession();

        var query = await (
            from ts in s.Query<TicketSaleMap>()
            join e in s.Query<EventMap>() on ts.Event.Id equals e.Id
            group ts by new { e.Id, e.Name } into g
            let revenue = g.Sum(x => (long?)x.PriceInCents) ?? 0
            orderby revenue descending
            select new TopByRevenueRow
            {
                EventId = g.Key.Id,
                Name = g.Key.Name,
                RevenueCents = revenue
            }
        ).Take(5).ToListAsync(ct);

        return query;
    }
}
