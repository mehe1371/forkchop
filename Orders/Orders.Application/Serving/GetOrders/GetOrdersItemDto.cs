namespace Orders.Application.Serving;

public class GetOrdersItemDto
{
    public Guid MenuItemId { get; set; }
    public Guid OrderItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public byte Count { get; set; }
}