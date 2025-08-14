namespace Application;

public record EventDto(Guid Id, string Name, DateTime StartsOn, DateTime EndsOn, string Location);
public record TicketDto(Guid Id, Guid EventId, string UserId, DateTime PurchaseDate, long PriceInCents);
public record TopByCountDto(Guid EventId, string Name, long SalesCount);
public record TopByRevenueDto(Guid EventId, string Name, long RevenueCents);
