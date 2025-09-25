using Authentication.Application.Abstractions;
using Authentication.Domain.SharedKernel;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;

namespace Authentication.Infrastructure.Database;

public class TokenDb(IDistributedCache cache) : ITokenDb
{
    public async Task<TokenUser?> Get(Guid refreshToken)
    {
        string? user = await cache.GetStringAsync(refreshToken.ToString());

        if (!string.IsNullOrEmpty(user))
            return JsonConvert.DeserializeObject<TokenUser>(user);

        return null;
    }

    public async Task Store(Guid refreshToken, TokenUser tokenData)
    {
        await cache.SetStringAsync(
            refreshToken.ToString(),
            JsonConvert.SerializeObject(tokenData)
        );
    }

    public async Task Remove(Guid refreshToken)
    {
        await cache.RemoveAsync(refreshToken.ToString());
    }
}