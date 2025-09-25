namespace Orders.Domain.Entities;

public class Staff : BaseEntity<Guid>
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Roles { get; private set; } = string.Empty;
    public Guid BranchId { get; private set; }
    public Branch Branch { get; private set; } = default!;

    private Staff() { }

    public static Result<Staff> Create(Guid id, string firstName, string lastName)
    {
        var staff = new Staff
        {
            Id = id,
            FirstName = firstName,
            LastName = lastName
        };
        return Pass(staff);
    }
}