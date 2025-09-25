using Framework.Infrastructure.Events;
using Framework.Contracts.Users;
using Management.Application.Abstractions;

namespace Management.Application.StaffManagement;

public class AddStaffRequestHandler(IManagementContext db, IOutboxQueue outbox) : BaseHandler<AddStaffRequest>
{
    public override async Task<Result> Handle(AddStaffRequest request, CancellationToken cancellationToken)
    {
        var result = Staff.Create(
            request.FirstName,
            request.LastName,
            request.UserName,
            request.Roles
        );
        if (!result.Successful)
            return Fail(result);

        var staff = result.Data;

        await db.Staff.AddAsync(staff);

        var @event = new CreateUserEvent(
            staff.Id,
            request.UserName,
            request.Password,
            request.Roles,
            $"{request.FirstName} {request.LastName}"
        );
        await outbox.Enqueue(result);

        await db.SaveChangesAsync(cancellationToken);

        return Pass();
    }
}