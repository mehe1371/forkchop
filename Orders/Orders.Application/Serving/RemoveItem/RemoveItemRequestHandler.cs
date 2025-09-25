using Orders.Application.Abstractions;

namespace Orders.Application.Serving;

public class RemoveItemRequestHandler(IOrdersContext db) : BaseHandler<RemoveItemRequest>
{
    public override async Task<Result> Handle(RemoveItemRequest request, CancellationToken cancellationToken)
    {
        var order = await db.Orders
            .SingleOrDefaultAsync(x => x.Id == request.OrderId);

        if (order is null)
            return Fail(Failure.NotFound, "سفارش موردنظر وجود ندارد");

        var result = order.RemoveItem(request.OrderItemId);
        if (!result.Successful)
            return Fail(result);

        await db.SaveChangesAsync(cancellationToken);

        return Pass();
    }
}