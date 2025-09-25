namespace Authentication.Domain.SharedKernel;

public class TokenUser
{
    public Guid Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Roles { get; set; } = string.Empty;
    public Guid? GroupId { get; set; }

    public TokenUser(Guid userId, string userName, string roles, Guid? groupId)
    {
        Id = userId;
        UserName = userName;
        Roles = roles;
        GroupId = groupId;
    }
}