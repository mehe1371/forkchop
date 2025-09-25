namespace Management.Application.MasterRecords;

public class AddFloorRequest : IRequest<Result>
{
    public Guid BranchId { get; set; }
    public byte Level { get; set; }
}