namespace asp_lesson_introduction.Configurers;

public static class OutputCacheConfigurer
{
    public static IServiceCollection ConfigureOutputCache(this IServiceCollection services)
    {
        services.AddOutputCache(options =>
        {
            options.AddBasePolicy(policy =>
            {
                policy.Expire(TimeSpan.FromSeconds(5));
            });
            
            options.AddPolicy("TestPolicy", policy =>
            {
                policy.Expire(TimeSpan.FromSeconds(60));
                policy.SetVaryByQuery("page");
                policy.Tag("Test");
            });
        });
        
        return services;
    }
}