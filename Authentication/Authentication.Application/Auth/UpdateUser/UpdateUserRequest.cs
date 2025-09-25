namespace Authentication.Application.Auth;

public class UpdateUserRequest : IRequest<Result>
{
    public Guid Id { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string? Roles { get; set; } = string.Empty;
}