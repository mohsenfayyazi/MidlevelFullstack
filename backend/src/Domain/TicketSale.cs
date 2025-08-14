namespace Domain;

public class TicketSale
{
    public virtual Guid Id { get; protected set; }
    public virtual Guid EventId { get; set; }
    public virtual string UserId { get; set; } = "";
    public virtual DateTime PurchaseDate { get; set; }
    public virtual long PriceInCents { get; set; }
}