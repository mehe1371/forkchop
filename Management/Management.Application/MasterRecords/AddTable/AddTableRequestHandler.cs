
using Management.Application.Abstractions;

namespace Management.Application.MasterRecords;

public class AddTableRequestHandler(IManagementContext db) : BaseHandler<AddTableRequest>
{
    public override async Task<Result> Handle(AddTableRequest request, CancellationToken cancellationToken)
    {
        var floor = await db.Floors
            .SingleOrDefaultAsync(x => x.Id == request.FloorId);

        if (floor is null)
            return Fail(Failure.NotFound, "طبقه موردنظر وجود ندارد");

        var result = floor.AddTable(request.Title);
        if (!result.Successful)
            return Fail(result);

        await db.SaveChangesAsync(cancellationToken);

        return Pass();
    }
}