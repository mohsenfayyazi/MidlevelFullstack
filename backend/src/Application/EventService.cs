using Infrastructure;

namespace Application;

public class EventService(IEventRepository repo) : IEventService
{
    private static readonly int[] Allowed = [30, 60, 180];

    public async Task<IReadOnlyList<EventDto>> GetUpcomingAsync(int windowDays, CancellationToken ct)
    {
        if (!Allowed.Contains(windowDays))
            throw new ArgumentOutOfRangeException(nameof(windowDays), "Use 30, 60, or 180.");

        var now = DateTime.UtcNow;
        var list = await repo.GetUpcomingAsync(now, TimeSpan.FromDays(windowDays), ct);

        return list.Select(e => new EventDto(
            e.Id, e.Name, e.StartsOn, e.EndsOn, e.Location
        )).ToList();
    }
}