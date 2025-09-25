namespace Management.Application.StaffManagement;

public class SearchStaffDto
{
    public List<SearchStaffResultDto> Results { get; set; } = [];
    public int Total { get; set; }
}