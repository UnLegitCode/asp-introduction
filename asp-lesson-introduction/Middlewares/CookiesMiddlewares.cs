namespace asp_lesson_introduction.Middlewares;

public static class CookiesMiddlewares
{
    private const string NameCookieKey = "name";
    
    public static void UseCookieMiddlewares(this IApplicationBuilder app)
    {
        app.Run(async context =>
        {
            // проверка наличия кука
            if (context.Request.Cookies.ContainsKey(NameCookieKey))
            {
                // удаление кука
                context.Response.Cookies.Delete(NameCookieKey);
                
                await context.Response.WriteAsync("Cookie deleted");
            }
            else
            {
                // добавление кука с настройками (или без)
                context.Response.Cookies.Append(NameCookieKey, new string('a', 4_092), new CookieOptions
                {
                    Secure = true,
                });
                
                await context.Response.WriteAsync("Cookie appended");   
            }
        });
    }
}