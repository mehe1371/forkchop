namespace Management.Application.MasterRecords;

public class UpdateBranchRequest : IRequest<Result>
{
    public Guid BranchId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}