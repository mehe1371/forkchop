using Orders.Application.Abstractions;
using Orders.Domain.Entities;

namespace Orders.Application.Serving;

public class PlaceOrderRequestHandler(IOrdersContext db) : BaseHandler<PlaceOrderRequest>
{
    public override async Task<Result> Handle(PlaceOrderRequest request, CancellationToken cancellationToken)
    {
        var table = await db.Tables
            .SingleOrDefaultAsync(x => x.Id == request.TableId);

        if (table is null)
            return Fail(Failure.NotFound, "میز موردنظر وجود ندارد");

        var server = await db.Staff
            .SingleAsync(x => x.Id == request.ServerId);

        var result = Order.Create(table);
        if (!result.Successful)
            return Fail(result);

        await db.Orders.AddAsync(result.Data);
        await db.SaveChangesAsync(cancellationToken);

        return Pass();
    }
}