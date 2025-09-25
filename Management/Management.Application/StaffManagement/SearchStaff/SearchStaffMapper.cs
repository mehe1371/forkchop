namespace Management.Application.StaffManagement;

public class SearchStaffMapper : Profile
{
    public SearchStaffMapper()
    {
        CreateMap<Staff, SearchStaffResultDto>();
    }
}