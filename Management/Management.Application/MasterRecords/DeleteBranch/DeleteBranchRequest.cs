namespace Management.Application.MasterRecords;

public class DeleteBranchRequest : IRequest<Result>
{
    public Guid BranchId { get; set; }
}