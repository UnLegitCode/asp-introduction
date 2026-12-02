using Microsoft.Extensions.Caching.Memory;

namespace asp_lesson_introduction.Caching;

public class MemoryCacheStrategy(IMemoryCache cache, ILogger<MemoryCacheStrategy> logger) : ICacheStrategy
{
    public async Task<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, ValueTask<T>> factory, CancellationToken ct)
    {
        if (cache.TryGetValue(key, out T? value))
        {
            logger.LogInformation("Cache hit");
            
            return value!;
        }
        
        logger.LogInformation("Cache miss");
        
        var newValue = await factory(ct);
        
        cache.Set(key, newValue, TimeSpan.FromSeconds(30));
        
        return newValue;
    }

    public Task InvalidateAsync(string key, CancellationToken ct)
    {
        logger.LogInformation("Invalidate: {Key}", key);
        
        cache.Remove(key);
        
        return Task.CompletedTask;
    }
}