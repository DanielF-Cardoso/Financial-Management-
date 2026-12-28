using Fiap.FinancialManagement.Infrastructure.Caching;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;

namespace Fiap.FinancialManagement.UnitTests.Infrastructure;

public class MemoryCacheServiceTests
{
    private readonly MemoryCacheService _cacheService = new(
        new MemoryCache(new MemoryCacheOptions()), NullLogger<MemoryCacheService>.Instance);

    private int _calls;

    [Fact]
    public async Task GetOrCreateAsync_ReusesCachedValue()
    {
        await ReadAsync("first");
        await ReadAsync("first");

        Assert.Equal(1, _calls);
    }

    [Fact]
    public async Task Invalidate_ClearsOnlyTheGivenScope()
    {
        await ReadAsync("first");
        await ReadAsync("second");

        _cacheService.Invalidate("first");

        await ReadAsync("first");
        await ReadAsync("second");

        Assert.Equal(3, _calls);
    }

    private Task<int> ReadAsync(string scope)
    {
        return _cacheService.GetOrCreateAsync(scope, "key", () => Task.FromResult(++_calls));
    }
}
