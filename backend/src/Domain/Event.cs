namespace Domain;

public class Event
{
    public virtual Guid Id { get; protected set; }
    public virtual string Name { get; set; } = "";
    public virtual DateTime StartsOn { get; set; }
    public virtual DateTime EndsOn { get; set; }
    public virtual string Location { get; set; } = "";
}
