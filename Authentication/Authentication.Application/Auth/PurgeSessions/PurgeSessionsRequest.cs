namespace Authentication.Application.Auth;

public class PurgeSessionsRequest : IRequest<Result>
{
    public Guid UserId { get; set; }
}