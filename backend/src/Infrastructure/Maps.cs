using Domain;
using NHibernate.Mapping.Attributes;

namespace Infrastructure;

[Class(Table = "Events")]

public class EventMap
{
    [Id(Name = nameof(Event.Id), Column = "Id")]
    [Generator(1, Class = "assigned")] 
    public virtual Guid Id { get; set; }

    [Property(NotNull = true, Length = 255)]
    public virtual string Name { get; set; } = "";

    [Property(NotNull = true, Column = "StartsOn")]
    public virtual DateTime StartsOn { get; set; }

    [Property(NotNull = true, Column = "EndsOn")]
    public virtual DateTime EndsOn { get; set; }

    [Property(NotNull = true, Length = 255)]
    public virtual string Location { get; set; } = "";
}

[Class(Table = "TicketSales")]
public class TicketSaleMap
{
    [Id(Name = nameof(TicketSale.Id), Column = "Id")]
    [Generator(1, Class = "assigned")]
    public virtual Guid Id { get; set; }

    [Property(Column = "EventId", Insert = false, Update = false)]
    public virtual Guid EventId { get; protected set; }

    [Property(NotNull = true, Length = 128)]
    public virtual string UserId { get; set; } = "";

    [Property(NotNull = true)]
    public virtual DateTime PurchaseDate { get; set; }

    [Property(NotNull = true)]
    public virtual long PriceInCents { get; set; }

    [ManyToOne(ClassType = typeof(EventMap), Column = "EventId", NotNull = true)]
    public virtual EventMap Event { get; set; } = default!;
}