namespace Management.Application.StaffManagement;

public class SearchStaffRequest : IRequest<Result<SearchStaffDto>>
{
    public string? Name { get; set; } = string.Empty;
    public int? EmploymentDateFrom { get; set; }
    public int? EmploymentDateTo { get; set; }
    public int? BirthDateFrom { get; set; }
    public int? BirthDateTo { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}