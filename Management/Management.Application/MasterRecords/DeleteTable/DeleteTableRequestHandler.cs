using Management.Application.Abstractions;

namespace Management.Application.MasterRecords;

public class DeleteTableRequestHandler(IManagementContext db) : BaseHandler<DeleteTableRequest>
{
    public override async Task<Result> Handle(DeleteTableRequest request, CancellationToken cancellationToken)
    {
        var table = await db.Tables
            .Include(x => x.Orders)
            .SingleOrDefaultAsync(x => x.Id == request.TableId);

        if (table is null)
            return Fail(Failure.NotFound, "میز مورد نظر وجود ندارد");

        if (table.Orders.Any())
            return Fail(Failure.InvalidInput, "به دلیل وجود اطلاعات وابسته امکان حذف وجود ندارد");

        db.Tables.Remove(table);
        await db.SaveChangesAsync(cancellationToken);

        return Pass();
    }
}