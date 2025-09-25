namespace Management.Application.MasterRecords;

public class DisableTableRequest : IRequest<Result>
{
    public Guid TableId { get; set; }
}