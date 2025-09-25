using Orders.Domain.Entities;

namespace Orders.Application.Serving;

public class GetOrdersMapper : Profile
{
    public GetOrdersMapper()
    {
        CreateMap<Order, GetOrdersDto>();
        CreateMap<OrderItem, GetOrdersItemDto>();
    }
}