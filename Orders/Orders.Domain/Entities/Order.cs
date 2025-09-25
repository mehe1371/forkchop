using Orders.Domain.Enums;

namespace Orders.Domain.Entities;

public class Order : BaseEntity<Guid>
{
    public Guid TableId { get; private set; }
    public Table Table { get; private set; } = default!;
    public Guid ServerId { get; private set; }
    public Staff Server { get; private set; } = default!;
    public Guid? ExpoId { get; private set; }
    public Staff? Expo { get; private set; }
    public List<OrderItem> Items { get; private set; } = [];
    public OrderStatus Status { get; private set; }

    private Order() { }

    public static Result<Order> Create(Table table)
    {
        var order = new Order
        {
            Table = table,
            Status = OrderStatus.Processing
        };
        return Pass(order);
    }

    public Result<OrderItem> AddItem(MenuItem menuItem, byte quantity)
    {
        var item = Items.SingleOrDefault(x => x.MenuItem.Id == menuItem.Id);
        if (item is null)
        {
            var result = OrderItem.Create(menuItem, quantity);
            if (!result.Successful)
                return Fail(result);

            var orderItem = result.Data;
            Items.Add(orderItem);

            return Pass(orderItem);
        }
        else
        {
            var result = item.Add();
            if (!result.Successful)
                return Fail(result);

            return Pass(item);
        }
    }

    public Result RemoveItem(Guid orderItemId)
    {
        var item = Items.SingleOrDefault(x => x.Id == orderItemId);
        if (item is null)
            return Fail(Failure.InvalidInput, "آیتم موردنظر وجود ندارد");

        if (item.Quantity == 1)
        {
            Items.Remove(item);
            return Pass();
        }

        var result = item.Reduce();
        if (!result.Successful)
            return Fail(result);

        return Pass();
    }

    public Result Cancel()
    {
        if (Status == OrderStatus.Served)
            return Fail(Failure.InvalidInput, "سفارش مورد نظر تحویل داده شده است");

        Status = OrderStatus.Served;
        RefreshTimestamp();

        return Pass();
    }
}