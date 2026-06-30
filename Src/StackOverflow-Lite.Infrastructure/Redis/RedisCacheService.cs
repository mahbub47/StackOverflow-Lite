using Microsoft.Extensions.Caching.Distributed;
using StackOverflow_Lite.Application.Contracts;
using System.Text.Json;

namespace StackOverflow_Lite.Infrastructure.Redis;

public class RedisCacheService(IDistributedCache distributedCache) : ICacheService
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };
    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        string? cachedValue = await distributedCache.GetStringAsync(key, cancellationToken);
        if (cachedValue is null) return default;
        return JsonSerializer.Deserialize<T>(cachedValue, SerializerOptions);
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        await distributedCache.RemoveAsync(key, cancellationToken);
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
    {
        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(5)
        };

        string serializedValue = JsonSerializer.Serialize(value, SerializerOptions);
        await distributedCache.SetStringAsync(key, serializedValue, options, cancellationToken);
    }
}
