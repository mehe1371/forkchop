namespace Framework.Contracts.Users;

public record UpdateUserEvent(
    Guid userId,
    string userName,
    string displayName,
    string? roles
);