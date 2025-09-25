namespace Authentication.Application.Auth;

public class ActivateUserRequest : IRequest<Result>
{
    public Guid UserId { get; set; }
}