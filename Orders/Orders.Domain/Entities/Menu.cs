namespace Orders.Domain.Entities;

public class Menu : BaseEntity<Guid>
{
    public Guid BranchId { get; private set; }
    public Branch Branch { get; private set; } = default!;
    public List<MenuItem> Items { get; private set; } = [];
    private Menu() { }

    public static Result<Menu> Create()
    {
        var menu = new Menu();

        return Pass(menu);
    }
}