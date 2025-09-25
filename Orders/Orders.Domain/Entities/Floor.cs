namespace Orders.Domain.Entities;

public class Floor : BaseEntity<Guid>
{
    public byte Level { get; private set; }
    public List<Table> Tables { get; private set; } = [];

    private Floor() { }

    public static Result<Floor> Create(Guid id, byte level)
    {
        var floor = new Floor
        {
            Id = id,
            Level = level
        };
        return Pass(floor);
    }
}