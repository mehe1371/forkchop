namespace Management.Application.MasterRecords;

public class AddTableRequest : IRequest<Result>
{
    public Guid FloorId { get; set; }
    public string Title { get; set; } = string.Empty;
}