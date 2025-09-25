namespace Authentication.Domain.Entities;

public class Session : BaseEntity<Guid>
{
    public Guid RefreshToken { get; private set; }

    private Session() { }

    public static Result<Session> Create()
    {
        var session = new Session
        {
            Id = Guid.NewGuid(),
            RefreshToken = Guid.NewGuid()
        };
        return Pass(session);
    }
}