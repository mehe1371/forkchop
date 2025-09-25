using Management.Application.Abstractions;

namespace Management.Application.MasterRecords;

public class DisableTableRequestHandler(IManagementContext db) : BaseHandler<DisableTableRequest>
{
    public override async Task<Result> Handle(DisableTableRequest request, CancellationToken cancellationToken)
    {
        var table = await db.Tables
            .SingleOrDefaultAsync(x => x.Id == request.TableId);

        if (table is null)
            return Fail(Failure.NotFound, "میز موردنظر وجود ندارد");

        var result = table.Disable();
        if (!result.Successful)
            return Fail(result);

        await db.SaveChangesAsync(cancellationToken);

        return Pass();
    }
}