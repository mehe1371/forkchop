using Management.Application.Abstractions;

namespace Management.Application.MasterRecords;

public class DisableBranchRequestHandler(IManagementContext db) : BaseHandler<DisableBranchRequest>
{
    public override async Task<Result> Handle(DisableBranchRequest request, CancellationToken cancellationToken)
    {
        var branch = await db.Branches
            .SingleOrDefaultAsync(x => x.Id == request.BranchId);

        if (branch is null)
            return Fail(Failure.NotFound, "شعبه موردنظر وجود ندارد");

        var result = branch.Disable();
        if (!result.Successful)
            return Fail(result);
        
        await db.SaveChangesAsync(cancellationToken);

        return Pass();
    }
}