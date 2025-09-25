using Management.Application.Abstractions;

namespace Management.Application.MasterRecords;

public class DeleteBranchRequestHandler(IManagementContext db) : BaseHandler<DeleteBranchRequest>
{
    public override async Task<Result> Handle(DeleteBranchRequest request, CancellationToken cancellationToken)
    {
        var branch = await db.Branches
            .Include(x => x.Floors)
            .SingleOrDefaultAsync(x => x.Id == request.BranchId);

        if (branch is null)
            return Fail(Failure.NotFound, "شعبه مورد نظر وجود ندارد");

        if (branch.Floors.Any())
            return Fail(Failure.InvalidInput, "به دلیل وجود اطلاعات وابسته امکان حذف وجود ندارد");

        db.Branches.Remove(branch);
        await db.SaveChangesAsync(cancellationToken);

        return Pass();
    }
}