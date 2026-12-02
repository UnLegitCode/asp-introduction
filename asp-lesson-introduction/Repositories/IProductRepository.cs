using asp_lesson_introduction.Models;

namespace asp_lesson_introduction.Repositories;

public interface IProductRepository
{
    Task<List<Product>> FindAll(CancellationToken ct);
    
    Task<Product?> FindById(int id, CancellationToken ct);
    
    Task<Product> Add(Product product, CancellationToken ct);
}