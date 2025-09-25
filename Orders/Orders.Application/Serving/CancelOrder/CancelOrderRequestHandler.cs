using Orders.Application.Abstractions;

namespace Orders.Application.Serving;

public class CancelOrderRequestHandler(IOrdersContext db) : BaseHandler<CancelOrderRequest>
{
    public override async Task<Result> Handle(CancelOrderRequest request, CancellationToken cancellationToken)
    {
        var order = await db.Orders
            .SingleOrDefaultAsync(x => x.Id == request.OrderId);

        if (order is null)
            return Fail(Failure.NotFound, "سفارش مورد نظر وجود ندارد");

        var result = order.Cancel();
        if (!result.Successful)
            return Fail(result);

        await db.SaveChangesAsync(cancellationToken);

        return Pass();
    }
}