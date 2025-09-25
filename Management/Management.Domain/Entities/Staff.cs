namespace Management.Domain.Entities;

public class Staff : BaseEntity<Guid>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Roles { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateOnly BirthDate { get; set; }
    public DateOnly EmploymentDate { get; set; }

    private Staff() { }

    public static Result<Staff> Create(
        string firstName,
        string lastName,
        string userName,
        string roles)
    {
        var staff = new Staff
        {
            Id = Guid.NewGuid(),
            FirstName = firstName,
            LastName = lastName,
            Roles = roles,
            UserName = userName,
            IsActive = true
        };
        return Pass(staff);
    }

    public Result Update(
        string firstName,
        string lastName,
        string roles,
        bool isActive)
    {
        FirstName = firstName;
        LastName = lastName;
        Roles = roles;
        IsActive = isActive;

        return Pass();
    }
}