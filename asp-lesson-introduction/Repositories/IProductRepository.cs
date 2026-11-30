using asp_lesson_introduction.Models;

namespace asp_lesson_introduction.Repositories;

public interface IProductRepository
{
    Task<List<Product>> FindAll();
    
    Task<Product?> FindById(int id);
    
    Task<Product> Add(Product product);
}