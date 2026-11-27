using asp_lesson_introduction.Models;

namespace asp_lesson_introduction.Routes;

public static class ProductRoutes
{
    public static void MapProducts(this IEndpointRouteBuilder app)
    {
        // список товаров, которые будем отдавать
        List<Product> products = [
            new(1, "Ноутбук", 50_000m),
            new(2, "Мышь", 25m),
            new (3, "Клавиатура", 1_000m)
        ];
        
        // получение полного списка товаров
        app.MapGet("/products", () => Microsoft.AspNetCore.Http.Results.Ok(products));

        // получение конкретного товара по ID
        app.MapGet("/products/{id:int}", (int id) =>
        {
            var product = products.FirstOrDefault(p => p.Id == id);

            return product is null ? Microsoft.AspNetCore.Http.Results.NotFound(new
            {
                Message = $"No product found with id: {id}"
            }) : Microsoft.AspNetCore.Http.Results.Ok(product);
        });

        // создание нового товара по имени и цене из тела запроса
        app.MapPost("/products", (Product product) =>
        {
            var errors = new Dictionary<string, string[]>();

            if (string.IsNullOrWhiteSpace(product.Name))
            {
                errors["Name"] = ["Имя обязательно"];
            }

            if (product.Price <= 0)
            {
                errors["Price"] = ["Цена должна быть положительной"];
            }

            if (errors.Count > 0)
            {
                return Microsoft.AspNetCore.Http.Results.ValidationProblem(errors);
            }
            
            product = product with
            {
                Id = products.Max(p => p.Id) + 1
            };
            
            products.Add(product);

            return Microsoft.AspNetCore.Http.Results.Created($"/products/{product.Id}", product);
        });

        // удаление конкретного товара по ID
        app.MapDelete("/products/{id:int}", (int id) =>
        {
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product is null)
            {
                return Microsoft.AspNetCore.Http.Results.NotFound(new
                {
                    Message = $"No product found with id: {id}"
                });
            }
            
            products.Remove(product);
            
            return Microsoft.AspNetCore.Http.Results.NoContent();
        });
    }
}