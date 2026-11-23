using asp_lesson_introduction.Configurations;
using asp_lesson_introduction.Services;

var builder = WebApplication.CreateBuilder(args);

// builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("Mail"));

// builder.Services.AddSingleton<TestService>();

// Добавление нашего собственного источника конфигурации
builder.Configuration.AddMySource("Hello World!");

Console.WriteLine($"ApplicationName: {builder.Configuration["ApplicationName"]}");
Console.WriteLine($"GroupName: {builder.Configuration["GroupName"]}");
Console.WriteLine($"CustomProvider: {builder.Configuration["CustomProvider"]}");

var app = builder.Build();

// app.Services.GetRequiredService<TestService>().Test();

// app.Run();