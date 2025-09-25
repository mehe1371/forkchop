using Management.Application.Abstractions;

namespace Management.Application.MasterRecords;

public class DisableFloorRequestHandler(IManagementContext db) : BaseHandler<DisableFloorRequest>
{
    public override async Task<Result> Handle(DisableFloorRequest request, CancellationToken cancellationToken)
    {
        var floor = await db.Floors
            .SingleOrDefaultAsync(x => x.Id == request.FloorId);

        if (floor is null)
            return Fail(Failure.NotFound, "طبقه موردنظر وجود ندارد");

        var result = floor.Disable();
        if (!result.Successful)
            return Fail(result);

        await db.SaveChangesAsync(cancellationToken);

        return Pass();
    }
}