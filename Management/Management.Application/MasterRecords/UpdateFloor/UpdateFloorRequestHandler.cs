using Management.Application.Abstractions;

namespace Management.Application.MasterRecords;

public class UpdateFloorRequestHandler(IManagementContext db) : BaseHandler<UpdateFloorRequest>
{
    public override async Task<Result> Handle(UpdateFloorRequest request, CancellationToken cancellationToken)
    {
        var floor = await db.Floors
            .SingleOrDefaultAsync(x => x.Id == request.FloorId);

        if (floor is null)
            return Fail(Failure.NotFound, "طبقه مورد نظر وجود ندارد");

        var result = floor.Update(request.Level);
        if (!result.Successful)
            return Fail(result);

        await db.SaveChangesAsync(cancellationToken);

        return Pass();
    }
}