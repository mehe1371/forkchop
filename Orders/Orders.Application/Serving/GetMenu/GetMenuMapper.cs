using Orders.Domain.Entities;

namespace Orders.Application.Serving;

public class GetMenuMapper : Profile
{
    public GetMenuMapper()
    {
        CreateMap<Menu, GetMenuDto>();
        CreateMap<MenuItem, GetMenuItemDto>();
    }
}