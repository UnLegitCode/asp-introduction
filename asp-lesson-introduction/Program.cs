using asp_lesson_introduction.Caching;
using asp_lesson_introduction.Db;
using asp_lesson_introduction.Repositories;
using asp_lesson_introduction.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(
    builder.Configuration.GetConnectionString("Postgres")
));

builder.Services.AddMemoryCache();

builder.Services.AddScoped<IProductRepository, EfProductRepository>();
builder.Services.AddSingleton<ICacheStrategy, MemoryCacheStrategy>();
builder.Services.AddScoped<ProductService>();

var app = builder.Build();

app.Run();
