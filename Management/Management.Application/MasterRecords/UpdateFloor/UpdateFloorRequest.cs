namespace Management.Application.MasterRecords;

public class UpdateFloorRequest : IRequest<Result>
{
    public Guid FloorId { get; set; }
    public byte Level { get; set; }
}