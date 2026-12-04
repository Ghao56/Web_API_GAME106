using Microsoft.Extensions.Caching.Memory;

namespace Gam106School.Auth;

public sealed class TokenDenylist(IMemoryCache cache)
{
    public void Deny(string tokenId, DateTimeOffset expiresAt)
    {
        var timeToLive = expiresAt - DateTimeOffset.UtcNow;
        if (timeToLive > TimeSpan.Zero)
        {
            cache.Set(CacheKey(tokenId), true, timeToLive);
        }
    }

    public bool IsDenied(string tokenId) => cache.TryGetValue(CacheKey(tokenId), out _);

    private static string CacheKey(string tokenId) => $"revoked-token:{tokenId}";
}
