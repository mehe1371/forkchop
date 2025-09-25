using Framework.Infrastructure.Api;

namespace Orders.Application.Serving;

public class AddItemRequest : IRequest<Result<Guid>>
{
    [RequestOwner]
    public Guid ServerId { get; set; }
    public Guid OrderId { get; set; }
    public Guid MenuItemId { get; set; }
    public byte Quantity { get; set; }
}