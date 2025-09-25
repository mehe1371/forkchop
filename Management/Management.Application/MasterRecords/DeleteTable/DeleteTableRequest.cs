namespace Management.Application.MasterRecords;

public class DeleteTableRequest : IRequest<Result>
{
    public Guid TableId { get; set; }
}