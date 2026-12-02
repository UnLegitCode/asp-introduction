using asp_lesson_introduction.Caching;
using asp_lesson_introduction.Dtos;
using asp_lesson_introduction.Mappers;
using asp_lesson_introduction.Repositories;

namespace asp_lesson_introduction.Services;

public class ProductService(IProductRepository repository, ICacheStrategy cacheStrategy)
{
    private const string ProductListCacheKey = "ProductList";
    
    public async Task<List<ProductDto>> ListProducts(CancellationToken ct)
    {
        return await cacheStrategy.GetOrCreateAsync(ProductListCacheKey, async cancellationToken =>
        {
            var products = await repository.FindAll(cancellationToken);

            return products.ToDto();
        }, ct);
    }

    public async Task<ProductDto> GetProductById(int id, CancellationToken ct)
    {
        var product = await repository.FindById(id, ct);

        return product is null ? throw new KeyNotFoundException("Product not found") : product.ToDto();
    }

    public async Task<ProductDto> CreateProduct(ProductCreateDto dto, CancellationToken ct)
    {
        var product = await repository.Add(dto.ToModel(), ct);
        
        await cacheStrategy.InvalidateAsync(ProductListCacheKey, ct);
        
        return product.ToDto();
    }
}