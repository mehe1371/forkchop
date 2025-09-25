using Framework.Infrastructure.Api;

namespace Orders.Application.Serving;

public class GetOrdersRequest : IRequest<Result<List<GetOrdersDto>>>
{
    [RequestOwner]
    public Guid ServerId { get; set; }
}