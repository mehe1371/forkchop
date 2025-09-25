using Orders.Application.Abstractions;

namespace Orders.Application.Serving;

public class AddItemRequestHandler(IOrdersContext db) : BaseHandler<AddItemRequest, Guid>
{
    public override async Task<Result<Guid>> Handle(AddItemRequest request, CancellationToken cancellationToken)
    {
        var order = await db.Orders
            .SingleOrDefaultAsync(x => x.Id == request.OrderId);
        if (order is null)
            return Fail(Failure.NotFound, "سفارش موردنظر وجود ندارد");

        var server = await db.Staff
            .Include(x => x.Branch)
            .SingleAsync(x => x.Id == request.ServerId);

        var menu = await db.Menus
            .Include(x => x.Items.Where(item => item.Id == request.MenuItemId))
            .SingleOrDefaultAsync(x => x.Items.Any(item => item.Id == request.MenuItemId));

        if (menu is null)
            return Fail(Failure.NotFound, "آیتم موردنظر وجود ندارد");

        if (server.BranchId != menu.BranchId)
            return Fail(Failure.InvalidInput, "آیتم موردنظر مربوط به این شعبه نیست");

        var result = order.AddItem(menu.Items.First(), request.Quantity);
        if (!result.Successful)
            return Fail(result);

        return Pass(result.Data.Id);
    }
}