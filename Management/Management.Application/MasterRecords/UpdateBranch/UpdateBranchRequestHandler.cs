using Management.Application.Abstractions;

namespace Management.Application.MasterRecords;

public class UpdateBranchRequestHandler(IManagementContext db) : BaseHandler<UpdateBranchRequest>
{
    public override async Task<Result> Handle(UpdateBranchRequest request, CancellationToken cancellationToken)
    {
        var branch = await db.Branches
            .SingleOrDefaultAsync(x => x.Id == request.BranchId);

        if (branch is null)
            return Fail(Failure.NotFound, "شعبه مورد نظر وجود ندارد");

        var result = branch.Update(request.Name, request.Address);
        if (!result.Successful)
            return Fail(result);

        await db.SaveChangesAsync(cancellationToken);

        return Pass();
    }
}