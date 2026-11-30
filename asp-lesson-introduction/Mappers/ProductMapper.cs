using asp_lesson_introduction.Dtos;
using asp_lesson_introduction.Models;

namespace asp_lesson_introduction.Mappers;

public static class ProductMapper
{
    public static ProductDto ToDto(this Product product) => new(product.Id, product.Name, product.Price);
    
    public static List<ProductDto> ToDto(this List<Product> products) => [.. products.Select(ToDto)];

    public static Product ToModel(this ProductCreateDto dto) => new()
    {
        Name = dto.Name,
        Price = dto.Price
    };
}