namespace Management.Domain.Entities;

public class Table : BaseEntity<Guid>
{
    public string Title { get; set; } = string.Empty;
    public Guid FloorId { get; set; }
    public Floor Floor { get; set; } = default!;
    public List<Order> Orders { get; set; } = [];
    public bool IsActive { get; set; }

    private Table() { }
    public static Result<Table> Create(string title)
    {
        var table = new Table
        {
            Id = Guid.NewGuid(),
            Title = title
        };
        return Pass(table);
    }

    public Result Disable()
    {
        if (!IsActive)
            return Fail(Failure.InvalidInput, "میز مورد نظر غیرفعال است");

        IsActive = false;
        RefreshTimestamp();

        return Pass();
    }
}