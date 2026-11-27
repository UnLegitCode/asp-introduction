using System.Text.Json;
using asp_lesson_introduction.Loggers;
using asp_lesson_introduction.Models;
using asp_lesson_introduction.Repositories;
using asp_lesson_introduction.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddFile(Path.Combine(builder.Environment.ContentRootPath, "logs.txt"));

builder.Services.AddSingleton<IProductRepository, InMemoryProductRepository>();
builder.Services.AddSingleton<ProductService>();

var app = builder.Build();

// создание маршрутов для работы с товарами
// app.MapProducts();

// создание маршрута для домашней страницы с HTML-содержимым
// app.MapHome();

var productService = app.Services.GetRequiredService<ProductService>();

app.Logger.LogInformation("Product list: {ProductList}", JsonSerializer.Serialize(productService.ListProducts()));

// productService.UpdateProduct(new Product(1, "", 0));

app.Run();