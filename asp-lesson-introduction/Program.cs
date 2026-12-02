using asp_lesson_introduction.Caching;
using asp_lesson_introduction.Db;
using asp_lesson_introduction.Dtos;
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
    options.InstanceName = "ProductService";
});

builder.Services.AddHybridCache(options =>
{
    options.DefaultEntryOptions = new HybridCacheEntryOptions
    {
        LocalCacheExpiration =  TimeSpan.FromSeconds(30),
        Expiration =  TimeSpan.FromMinutes(2)
    };
});

builder.Services.AddScoped<IProductRepository, EfProductRepository>();
builder.Services.AddSingleton<ICacheStrategy, HybridCacheStrategy>();
builder.Services.AddScoped<ProductService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();
}

app.MapGet("/products", async (ProductService service, CancellationToken ct) => await service.ListProducts(ct));

app.MapGet("/products/{id:int}", async (ProductService service, int id, CancellationToken ct) =>
{
    try
    {
        return Results.Ok(await service.GetProductById(id, ct));
    }
    catch (KeyNotFoundException)
    {
        return Results.NotFound();
    }
});

app.MapPost("/products", async (ProductService service, ProductCreateDto dto, CancellationToken ct) =>
{
    var product = await service.CreateProduct(dto, ct);
    
    return Results.Created($"/products/{product.Id}", product);
});

app.Run();