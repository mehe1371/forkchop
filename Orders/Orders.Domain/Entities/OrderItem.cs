namespace Orders.Domain.Entities;

public class OrderItem : BaseEntity<Guid>
{
    public Guid MenuItemId { get; private set; }
    public MenuItem MenuItem { get; private set; } = default!;
    public byte Quantity { get; private set; }
    public Guid OrderId { get; private set; }
    public Order Order { get; private set; } = default!;

    private OrderItem() { }

    public static Result<OrderItem> Create(MenuItem menuItem, byte quantity)
    {
        var orderItem = new OrderItem
        {
            MenuItem = menuItem,
            Quantity = quantity
        };
        return Pass(orderItem);
    }

    public Result Add()
    {
        Quantity++;
        RefreshTimestamp();

        return Pass();
    }

    public Result Reduce()
    {
        if (Quantity == 1)
            return Fail(Failure.InvalidInput, "تعداد سفارش از این آیتم یک عدد است");

        Quantity--;
        RefreshTimestamp();

        return Pass();
    }
}