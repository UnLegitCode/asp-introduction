using asp_lesson_introduction.Configurers;
using Microsoft.AspNetCore.OutputCaching;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureOutputCache();

var app = builder.Build();

app.UseOutputCache();

app.MapGet("/", (ILogger<Program> logger, int page, string sort) =>
{
    logger.LogInformation("Page: {Page}", page);
    
    return new
    {
        Time = DateTime.Now.ToLongTimeString(),
        Page = page
    };
}).CacheOutput("TestPolicy");

app.MapGet("/invalidate", async (ILogger<Program> logger, IOutputCacheStore store, CancellationToken ct) =>
{
    logger.LogInformation("Invalidating output cache");
    
    await store.EvictByTagAsync("Test", ct);

    return new
    {
        Ok = true
    };
});

app.Run();