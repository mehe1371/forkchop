using Framework.Infrastructure.Api;

namespace Orders.Application.Serving;

public class PlaceOrderRequest : IRequest<Result>
{
    [RequestOwner]
    public Guid ServerId { get; set; }
    public Guid TableId { get; set; }
}