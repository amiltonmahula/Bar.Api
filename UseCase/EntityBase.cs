public abstract class EntityBase
{
    public Guid Id { get; init; }

    public DateTime StartDate { get; private set; } = DateTime.Now;
}