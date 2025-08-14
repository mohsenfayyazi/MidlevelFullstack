namespace Application;

public interface IEventService
{
    Task<IReadOnlyList<EventDto>> GetUpcomingAsync(int windowDays, CancellationToken ct);
}