using Management.Application.Abstractions;

namespace Management.Application.MasterRecords;

public class DeleteFloorRequestHandler(IManagementContext db) : BaseHandler<DeleteFloorRequest>
{
    public override async Task<Result> Handle(DeleteFloorRequest request, CancellationToken cancellationToken)
    {
        var floor = await db.Floors
            .Include(x => x.Tables)
            .SingleOrDefaultAsync(x => x.Id == request.FloorId);

        if (floor is null)
            return Fail(Failure.NotFound, "طبقه مورد نظر وجود ندارد");

        if (floor.Tables.Any())
            return Fail(Failure.InvalidInput, "به دلیل وجود اطلاعات وابسته امکان حذف وجود ندارد");

        db.Floors.Remove(floor);
        await db.SaveChangesAsync(cancellationToken);

        return Pass();
    }
}