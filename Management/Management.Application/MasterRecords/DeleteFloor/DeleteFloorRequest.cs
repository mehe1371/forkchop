namespace Management.Application.MasterRecords;

public class DeleteFloorRequest : IRequest<Result>
{
    public Guid FloorId { get; set; }
}