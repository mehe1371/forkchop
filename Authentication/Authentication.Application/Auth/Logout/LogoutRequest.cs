namespace Authentication.Application.Auth;

public class LogoutRequest : IRequest<Result>
{
    public Guid RefreshToken { get; set; }
}