namespace Orders.Domain.Entities;

public class MenuItem : BaseEntity<Guid>
{
    public string Title { get; private set; } = string.Empty;
    public Guid MenuId { get; private set; }
    public Menu Menu { get; private set; } = default!;

    private MenuItem() { }

    public static Result<MenuItem> Create(Menu menu, string title)
    {
        var menuItem = new MenuItem
        {
            Title = title,
            Menu = menu
        };
        return Pass(menuItem);
    }
}