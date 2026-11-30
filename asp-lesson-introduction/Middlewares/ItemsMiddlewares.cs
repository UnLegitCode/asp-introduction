namespace asp_lesson_introduction.Middlewares;

public static class ItemsMiddlewares
{
    public static void UseItemsMiddlewares(this IApplicationBuilder app)
    {
        app.Use(async (context, next) =>
        {
            // установка значения по ключу
            context.Items[ContextItemsKeys.TextItemKey] = "Hello World!";
            // context.Items.Add(ContextItemsKeys.TextItemKey, "Hello World!");
    
            await next(context);
        });

        app.Run(async context =>
        {
            // удаление значения
            // context.Items.Remove(ContextItemsKeys.TextItemKey);
    
            // получение значения, если оно есть
            if (context.Items.TryGetValue(ContextItemsKeys.TextItemKey, out var text))
            {
                await Results.Text((string) text!).ExecuteAsync(context);
            }
        });
    }
}