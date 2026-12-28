using Fiap.FinancialManagement.Application.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Fiap.FinancialManagement.Infrastructure.Caching;

public class MemoryCacheService : ICacheService
{
    private static readonly TimeSpan Expiration = TimeSpan.FromMinutes(5);

    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<MemoryCacheService> _logger;

    public MemoryCacheService(IMemoryCache memoryCache, ILogger<MemoryCacheService> logger)
    {
        _memoryCache = memoryCache;
        _logger = logger;
    }

    public async Task<T> GetOrCreateAsync<T>(string scope, string key, Func<Task<T>> factory)
    {
        var cacheKey = $"{scope}:{GetVersion(scope)}:{key}";

        if (_memoryCache.TryGetValue(cacheKey, out T? cached) && cached is not null)
        {
            _logger.LogDebug("Cache hit for {CacheKey}", cacheKey);
            return cached;
        }

        _logger.LogDebug("Cache miss for {CacheKey}", cacheKey);

        var value = await factory();
        _memoryCache.Set(cacheKey, value, Expiration);

        return value;
    }

    public void Invalidate(string scope)
    {
        _memoryCache.Set(VersionKey(scope), Guid.NewGuid());
    }

    private Guid GetVersion(string scope)
    {
        return _memoryCache.GetOrCreate(VersionKey(scope), _ => Guid.NewGuid());
    }

    private static string VersionKey(string scope)
    {
        return $"version:{scope}";
    }
}
