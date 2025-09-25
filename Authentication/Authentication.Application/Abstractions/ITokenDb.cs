using Authentication.Domain.SharedKernel;

namespace Authentication.Application.Abstractions;

public interface ITokenDb
{
    Task<TokenUser?> Get(Guid refreshToken);
    Task Store(Guid refreshToken, TokenUser tokenData);
    Task Remove(Guid refreshToken);
}