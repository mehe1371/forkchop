using Orders.Application.Abstractions;

namespace Orders.Application.Serving;

public class GetOrdersRequestHandler(IOrdersContext db, IMapper mapper)
    : BaseHandler<GetOrdersRequest, List<GetOrdersDto>>
{
    public override async Task<Result<List<GetOrdersDto>>> Handle(GetOrdersRequest request, CancellationToken cancellationToken)
    {
        var orders = await db.Orders
            .Include(x => x.Items)
                .ThenInclude(x => x.MenuItem)
            .Where(x => x.Server.Id == request.ServerId)
            .ToListAsync();

        var dto = mapper.Map<List<GetOrdersDto>>(orders);

        return Pass(dto);
    }
}