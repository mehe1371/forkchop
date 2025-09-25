using Management.Application.Abstractions;

namespace Management.Application.MasterRecords;

public class AddBranchRequestHandler(IManagementContext db) : BaseHandler<AddBranchRequest>
{
    public override async Task<Result> Handle(AddBranchRequest request, CancellationToken cancellationToken)
    {
        var result = Branch.Create(request.Name, request.Address);
        if (!result.Successful)
            return Fail(result);

        await db.Branches.AddAsync(result.Data);
        await db.SaveChangesAsync(cancellationToken);

        return Pass();
    }
}