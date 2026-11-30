namespace asp_lesson_introduction.Caching;

public interface ICacheStrategy
{
    Task<T> GetOrCreatAsync<T>(string key, Func<Task<T>> factory);
    
    Task InvalidateAsync(string key);
}