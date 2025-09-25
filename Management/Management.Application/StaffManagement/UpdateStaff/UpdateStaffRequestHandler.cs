using Management.Application.Abstractions;

namespace Management.Application.StaffManagement;

public class UpdateStaffRequestHandler(IManagementContext db) : BaseHandler<UpdateStaffRequest>
{
    public override async Task<Result> Handle(UpdateStaffRequest request, CancellationToken cancellationToken)
    {
        var staff = await db.Staff
            .SingleOrDefaultAsync(x => x.Id == request.Id);

        if (staff is null)
            return Fail(Failure.NotFound, "پرسنل مورد نظر وجود ندارد");

        var result = staff.Update(
            request.FirstName,
            request.LastName,
            request.Roles,
            request.IsActive
        );
        if (!result.Successful)
            return Fail(result);

        await db.SaveChangesAsync(cancellationToken);

        return Pass();
    }
}