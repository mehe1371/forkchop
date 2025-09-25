namespace Orders.Application.Serving;

public class CancelOrderRequest : IRequest<Result>
{
    public Guid OrderId { get; set; }
}