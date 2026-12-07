using asp_lesson_introduction.Db;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(
    builder.Configuration.GetConnectionString("Postgres")
));

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.MapControllers();

app.Run();