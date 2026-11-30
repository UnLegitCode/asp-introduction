using Microsoft.Extensions.Caching.Memory;

namespace asp_lesson_introduction.Caching;

public class MemoryCacheStrategy(IMemoryCache cache) : ICacheStrategy
{
    public async Task<T> GetOrCreatAsync<T>(string key, Func<Task<T>> factory)
    {
        if (cache.TryGetValue(key, out T? value))
        {
            return value!;
        }
        
        var newValue = await factory();
        
        cache.Set(key, newValue, TimeSpan.FromSeconds(30));
        
        return newValue;
    }

    public Task InvalidateAsync(string key)
    {
        cache.Remove(key);
        
        return Task.CompletedTask;
    }
}