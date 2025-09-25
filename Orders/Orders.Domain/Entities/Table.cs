namespace Orders.Domain.Entities;

public class Table : BaseEntity<Guid>
{
    public string Title { get; private set; } = string.Empty;
    public byte Capacity { get; private set; }
    public bool Occupied { get; private set; }
    public static Result<Table> Create()
    {
        var table = new Table();

        return Pass(table);
    }
}