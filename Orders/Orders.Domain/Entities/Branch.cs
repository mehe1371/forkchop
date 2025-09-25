namespace Orders.Domain.Entities;

public class Branch : BaseEntity<Guid>
{
    public string Name { get; set; } = string.Empty;
    public List<Menu> Menus { get; set; } = [];
    public List<Floor> Floors { get; set; } = [];
    public List<Staff> Staff { get; set; } = [];

    private Branch() { }

    public static Result<Branch> Create(Guid id, string name)
    {
        var branch = new Branch
        {
            Id = id,
            Name = name
        };
        return Pass(branch);
    }
}