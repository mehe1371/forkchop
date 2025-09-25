namespace Management.Application.MasterRecords;

public class AddBranchRequest : IRequest<Result>
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}