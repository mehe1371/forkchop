namespace Authentication.Application.Auth;

public class SuspendUserRequest : IRequest<Result>
{
    public Guid UserId { get; set; }
}