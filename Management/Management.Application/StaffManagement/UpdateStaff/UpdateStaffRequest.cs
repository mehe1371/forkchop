namespace Management.Application.StaffManagement;

public class UpdateStaffRequest : IRequest<Result>
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int EmploymentDate { get; set; }
    public int BirthDate { get; set; }
    public string Roles { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}