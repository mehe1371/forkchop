namespace Management.Domain.Entities;

public class Floor : BaseEntity<Guid>
{
    public byte Level { get; set; }
    public List<Table> Tables { get; set; } = [];
    public bool IsActive { get; set; }

    private Floor() { }

    public static Result<Floor> Create(byte level)
    {
        var floor = new Floor
        {
            Id = Guid.NewGuid(),
            Level = level
        };
        return Pass(floor);
    }

    public Result Update(byte level)
    {
        Level = level;

        return Pass();
    }

    public Result AddTable(string title)
    {
        if (Tables.Any(x => x.Title == title))
            return Fail(Failure.InvalidInput, "نام وارد شده تکراری است");

        var result = Table.Create(title);
        if (!result.Successful)
            return Fail(result);

        Tables.Add(result.Data);

        return Pass();
    }

    public Result Disable()
    {
        if (!IsActive)
            return Fail(Failure.InvalidInput, "طبقه مورد نظر غیرفعال است");

        IsActive = false;
        RefreshTimestamp();

        return Pass();
    }
}