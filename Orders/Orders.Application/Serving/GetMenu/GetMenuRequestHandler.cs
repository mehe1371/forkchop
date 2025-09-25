using Orders.Application.Abstractions;

namespace Orders.Application.Serving;

public class GetMenuRequestHandler(IOrdersContext db, IMapper mapper) : BaseHandler<GetMenuRequest, List<GetMenuDto>>
{
    public override async Task<Result<List<GetMenuDto>>> Handle(GetMenuRequest request, CancellationToken cancellationToken)
    {
        var menus = await db.Staff
            .Where(s => s.Id == request.ServerId)
            .SelectMany(s => s.Branch.Menus)
            .ToListAsync();

        var dto = mapper.Map<List<GetMenuDto>>(menus);
        return Pass(dto);
    }
}