
namespace Authentication.Application.Auth;

public class CreateUserDto
{
    public string RefreshToken { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
}