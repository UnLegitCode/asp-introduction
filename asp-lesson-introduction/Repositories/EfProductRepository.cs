using asp_lesson_introduction.Db;
using asp_lesson_introduction.Models;
using Microsoft.EntityFrameworkCore;

namespace asp_lesson_introduction.Repositories;

public class EfProductRepository(AppDbContext context) : IProductRepository
{
    public async Task<List<Product>> FindAll() => await context.Products.ToListAsync();

    public async Task<Product?> FindById(int id)
    {
        return await context.Products.Where(product => product.Id == id).FirstOrDefaultAsync();
    }

    public async Task<Product> Add(Product product)
    {
        await context.Products.AddAsync(product);
        await context.SaveChangesAsync();
        
        return product;
    }
}