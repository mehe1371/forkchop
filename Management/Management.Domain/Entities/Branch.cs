namespace Management.Domain.Entities;

public class Branch : BaseEntity<Guid>
{
    public string Title { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public Guid ManagerId { get; set; }
    public Staff Manager { get; set; } = default!;
    public List<Floor> Floors { get; set; } = [];
    public List<Order> Orders { get; set; } = [];
    public bool IsActive { get; set; }

    private Branch() { }

    public static Result<Branch> Create(string title, string address)
    {
        var branch = new Branch
        {
            Id = Guid.NewGuid(),
            Title = title,
            Address = address
        };
        return Pass(branch);
    }

    public Result Update(string title, string address)
    {
        Title = title;
        Address = address;
        RefreshTimestamp();

        return Pass();
    }

    public Result AddFloor(byte level)
    {
        if (Floors.Any(x => x.Level == level))
            return Fail(Failure.InvalidInput, "طبقه وارد شده تکراری است");

        var result = Floor.Create(level);
        if (!result.Successful)
            return Fail(result);

        Floors.Add(result.Data);

        return Pass();
    }

    public Result Disable()
    {
        if (!IsActive)
            return Fail(Failure.InvalidInput, "شعبه مورد نظر غیرفعال است");

        IsActive = false;
        RefreshTimestamp();

        return Pass();
    }
}