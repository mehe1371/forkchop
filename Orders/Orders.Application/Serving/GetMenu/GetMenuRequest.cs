using Framework.Infrastructure.Api;

namespace Orders.Application.Serving;

public class GetMenuRequest : IRequest<Result<List<GetMenuDto>>>
{
    [RequestOwner]
    public Guid ServerId { get; set; }
}