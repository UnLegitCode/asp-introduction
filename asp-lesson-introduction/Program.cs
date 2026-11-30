using asp_lesson_introduction;
using asp_lesson_introduction.Middlewares;
using asp_lesson_introduction.Models;
using asp_lesson_introduction.Session;
using Microsoft.Extensions.Caching.Distributed;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDistributedMemoryCache();

// builder.Services.AddSession(options =>
// {
//     options.IdleTimeout = TimeSpan.FromMinutes(5);
//     options.Cookie.Name = "OurSessionId";
// });

var app = builder.Build();

// app.UseSession();

// app.Run(async context =>
// {
//     if (context.Session.Keys.Contains("person"))
//     {
//         var person = context.Session.Get<Person>("person");
//         
//         await context.Response.WriteAsync($"Hello {person}!");
//     }
//     else
//     {
//         context.Session.Set("person", new Person("Vasya", 40));
//         
//         await context.Response.WriteAsync("Session initialized");
//     }
// });

// добавление middleware-обработчиков для демонстрации работы HttpContext.Items
// app.UseItemsMiddlewares();

// добавление middleware-обработчиков для демонстрации работы с куками
// app.UseCookieMiddlewares();

app.Run();