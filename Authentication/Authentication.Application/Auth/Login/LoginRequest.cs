namespace Authentication.Application.Auth;

public class LoginRequest : IRequest<Result<LoginDto>>
{
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}