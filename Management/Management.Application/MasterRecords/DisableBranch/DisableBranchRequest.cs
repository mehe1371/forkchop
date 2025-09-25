namespace Management.Application.MasterRecords;

public class DisableBranchRequest : IRequest<Result>
{
    public Guid BranchId { get; set; }
}