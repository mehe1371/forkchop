using Framework.Infrastructure.Api;

namespace Authentication.Application.Auth;

public class ChangePasswordRequest : IRequest<Result>
{
    [RequestOwner]
    internal Guid UserId { get; set; }
    public Guid RefreshToken { get; set; }
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}