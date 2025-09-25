
namespace Authentication.Application.Auth;

public class LoginDto
{
    public string? DisplayName { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
}