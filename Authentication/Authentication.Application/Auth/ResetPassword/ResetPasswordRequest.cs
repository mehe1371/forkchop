namespace Authentication.Application.Auth;

public class ResetPasswordRequest : IRequest<Result>
{
    public Guid RecoveryToken { get; set; }
    public string Password { get; set; } = string.Empty;
}