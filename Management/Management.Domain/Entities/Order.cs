namespace Management.Domain.Entities;

public class Order : BaseEntity<Guid>
{
    public Guid BranchId { get; private set; }
    public Branch Branch { get; private set; } = default!;
    public Guid TableId { get; private set; }
    public Table Table { get; private set; } = default!;


    private Order() { }

    public static Result<Order> Create(Guid id)
    {
        var order = new Order
        {
            Id = id
        };
        return Pass(order);
    }
}