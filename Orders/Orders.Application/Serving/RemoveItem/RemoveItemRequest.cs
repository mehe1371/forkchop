namespace Orders.Application.Serving;

public class RemoveItemRequest : IRequest<Result>
{
    public Guid OrderId { get; set; }
    public Guid OrderItemId { get; set; }
}