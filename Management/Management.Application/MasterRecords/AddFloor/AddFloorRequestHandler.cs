using Management.Application.Abstractions;

namespace Management.Application.MasterRecords;

public class AddFloorRequestHandler(IManagementContext db) : BaseHandler<AddFloorRequest>
{
    public override async Task<Result> Handle(AddFloorRequest request, CancellationToken cancellationToken)
    {
        var branch = await db.Branches
            .SingleOrDefaultAsync(x => x.Id == request.BranchId);

        if (branch is null)
            return Fail(Failure.NotFound, "شعبه مورد نظر وجود ندارد");

        var result = branch.AddFloor(request.Level);
        if (!result.Successful)
            return Fail(result);

        await db.SaveChangesAsync(cancellationToken);

        return Pass();
    }
}