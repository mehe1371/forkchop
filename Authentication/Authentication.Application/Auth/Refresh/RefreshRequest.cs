namespace Authentication.Application.Auth;

public class RefreshRequest : IRequest<Result<string>>
{
    public Guid RefreshToken { get; set; }
}