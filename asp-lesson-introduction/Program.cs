using asp_lesson_introduction;
using asp_lesson_introduction.Db;
using asp_lesson_introduction.Repositories;
using asp_lesson_introduction.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(
    builder.Configuration.GetConnectionString("Postgres")
));

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "BookService";
});
builder.Services.AddHybridCache(options =>
{
    options.DefaultEntryOptions = new HybridCacheEntryOptions
    {
        LocalCacheExpiration = TimeSpan.FromMinutes(2),
        Expiration = TimeSpan.FromMinutes(10)
    };
});

builder.Services.AddScoped<IBookRepository, EfBookRepository>();
builder.Services.AddScoped<IBookService, BookService>();

builder.Services.AddOutputCache(options =>
{
    options.AddPolicy(Keys.BookListHtmlPolicy, policy =>
    {
        policy
            .Expire(TimeSpan.FromMinutes(1))
            .SetVaryByQuery("author")
            .Tag(Keys.BookListPolicyTag, Keys.HtmlPolicyTag);
    });
    options.AddPolicy(Keys.BookListApiPolicy, policy =>
    {
        policy
            .Expire(TimeSpan.FromSeconds(30))
            .SetVaryByQuery("author")
            .Tag(Keys.BookListPolicyTag, Keys.ApiPolicyTag);
    });
    options.AddPolicy(Keys.BookHtmlPolicy, policy =>
    {
        policy
            .Expire(TimeSpan.FromMinutes(1))
            .SetVaryByRouteValue("id")
            .Tag(Keys.HtmlPolicyTag);
    });
    options.AddPolicy(Keys.BookApiPolicy, policy =>
    {
        policy
            .Expire(TimeSpan.FromSeconds(30))
            .SetVaryByRouteValue("id")
            .Tag(Keys.ApiPolicyTag);
    });
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();
}

app.UseOutputCache();
app.MapStaticAssets();
app.MapControllers();

app.Run();