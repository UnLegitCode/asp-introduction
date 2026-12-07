using asp_lesson_introduction.Db;
using asp_lesson_introduction.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(
    builder.Configuration.GetConnectionString("Postgres")
));

builder.Services.AddScoped<IBookRepository, EfBookRepository>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.MapControllers();

app.Run();