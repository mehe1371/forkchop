namespace Framework.Contracts.Users;

public record CreateUserEvent(
    Guid userId,
    string userName,
    string password,
    string roles,
    string displayName
);