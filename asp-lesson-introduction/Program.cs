using asp_lesson_introduction.DTOs;
using asp_lesson_introduction.Exceptions;
using asp_lesson_introduction.Mappers;
using asp_lesson_introduction.Repositories;
using asp_lesson_introduction.Services;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    // изменение папки со статическими файлами (по умолчанию wwwroot)
    // WebRootPath = "resources"
});

// регистрация зависимостей в DI-контейнере
builder.Services.AddSingleton<UserMapper>();
builder.Services.AddSingleton<IUserRepository, InMemoryUserRepository>();
builder.Services.AddSingleton<UserService>();

var app = builder.Build();

// Получение списка пользователей
app.MapGet("/users", (UserService service) => service.ListUsers());
// Получение конкретного пользователя по ID (или статус-код 404, если пользователь не найден)
app.MapGet("/users/{id:guid}", (UserService service, Guid id) =>
{
    try
    {
        // отправка JSON-результата с информацией о найденном пользователе
        return Results.Json(service.GetById(id));
    }
    catch (UserNotFoundException)
    {
        // отправка статус-кода 404 (NOT FOUND) в качестве сигнала, что пользователь не найден
        return Results.NotFound("User not found");
    }
});
// создание нового пользователя с возвратом статуса 201 (CREATED)
app.MapPost("/users", (UserService service, [FromBody] UserCreateDto dto) =>
{
    // создаем пользователя и отправляем в ответ статус код 201 (CREATED)
    // и информацию о созданном пользователе со сгенерированным ID
    return Results.Json(service.CreateUser(dto), statusCode: 201);
});
// полное обновление существующего пользователя (или статус-код 404, если пользователь не найден)
app.MapPut("/users", (UserService service, [FromBody] UserDto dto) =>
{
    try
    {
        // полное обновление пользователя и отправка информации об обновленном пользователе
        return Results.Json(service.UpdateUser(dto));
    }
    catch (UserNotFoundException)
    {
        // отправка статус-кода 404 (NOT FOUND) в качестве сигнала, что пользователь не найден
        return Results.NotFound("User not found");
    }
});
// частичное (только имя) обновление существующего пользователя (или статус-код 404, если пользователь не найден)
app.MapPatch("/users", (UserService service, [FromBody] UserNameUpdateDto dto) =>
{
    try
    {
        // частичное (только имя) обновление пользователя и отправка информации об обновленном пользователе
        return Results.Json(service.UpdateUserName(dto));
    } catch (UserNotFoundException)
    {
        // отправка статус-кода 404 (NOT FOUND) в качестве сигнала, что пользователь не найден
        return Results.NotFound("User not found");
    }
});
// удаление существующего пользователя по ID с возвратом статуса 204 (NO CONTENT)
app.MapDelete("/users/{id:guid}", (UserService service, Guid id) =>
{
    // удаление пользователя по ID
    service.DeleteUser(id);
    
    // отправка статус-кода 204 (NO CONTENT)
    return Results.NoContent();
});

// Добавление middleware для обработка файлов по умолчанию
// app.UseDefaultFiles();
// Добавление middleware для обработка статических файлов
// app.UseStaticFiles();

// Включение современного подхода к раздаче статических файлов
// (строго из директории проекта, т.к. определяется на этапе сборки)
// app.MapStaticAssets();

// Включение раздачи статических файлов из внешней папки (вне проекта)
// с добавлением для маршрута префикса '/assets'
// app.UseStaticFiles(new StaticFileOptions
// {
//     FileProvider = new PhysicalFileProvider( Path.Combine("C:/Users/Максим/Downloads/resources")),
//     RequestPath = "/assets"
// });

// путь к директории со статическими файлами
// var fileProvider = new PhysicalFileProvider(Path.Combine(app.Environment.ContentRootPath, "resources"));

// энд-поинт для получения статических файлов по относительному пути к файлу
// app.Map("/download/{**path}", async (string path, HttpContext context) =>
// {
//     // находим информацию о запрашиваемом файле
//     var fileInfo = fileProvider.GetFileInfo(path);
//
//     // проверяем, что файл существует
//     if (fileInfo.Exists)
//     {
//         // добавляем заголовок с MIME-типом файла, который определяется нами программно
//         context.Response.Headers.Append("Content-Type", GetMimeType(fileInfo.Name));
//         // отправляет в ответ файл
//         await context.Response.SendFileAsync(fileInfo);
//     }
//     else
//     {
//         // устанавливаем статус-код 404 (NOT FOUND), чтобы показать, что файл не существует
//         context.Response.StatusCode = 404;
//         // отправляем сообщение, что файл не существует
//         await context.Response.WriteAsync("File not found");
//     }
// });

app.Run();

// функция определения MIME-типа по расширению файла
// static string GetMimeType(string fileName)
// {
//     var fileExtension = fileName.Split(".").Last();
//
//     return fileExtension switch
//     {
//         "txt" => "text/plain",
//         "html" => "text/html",
//         "css" => "text/css",
//         "js" => "text/javascript",
//         "pdf" => "application/pdf",
//         _ => "text/plain"
//     };
// }