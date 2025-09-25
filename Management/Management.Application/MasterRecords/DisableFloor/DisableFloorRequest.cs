namespace Management.Application.MasterRecords;

public class DisableFloorRequest : IRequest<Result>
{
    public Guid FloorId { get; set; }
}