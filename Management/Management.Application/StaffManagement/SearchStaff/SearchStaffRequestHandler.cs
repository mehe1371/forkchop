
using Management.Application.Abstractions;

namespace Management.Application.StaffManagement;

public class SearchStaffRequestHandler(IManagementContext db, IMapper mapper) : BaseHandler<SearchStaffRequest, SearchStaffDto>
{
    public override async Task<Result<SearchStaffDto>> Handle(SearchStaffRequest request, CancellationToken cancellationToken)
    {
        var query = db.Staff
            .Where(staff =>
                (string.IsNullOrEmpty(request.Name) || staff.FirstName.Contains(request.Name) || staff.LastName.Contains(request.Name))
            );

        var total = await query.CountAsync();
        var results = await query
            .Skip(request.Page * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        var dto = new SearchStaffDto
        {
            Results = mapper.Map<List<SearchStaffResultDto>>(results),
            Total = total
        };
        return Pass(dto);
    }
}