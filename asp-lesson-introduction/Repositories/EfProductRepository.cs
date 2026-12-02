using asp_lesson_introduction.Db;
using asp_lesson_introduction.Models;
using Microsoft.EntityFrameworkCore;

namespace asp_lesson_introduction.Repositories;

public class EfProductRepository(AppDbContext context) : IProductRepository
{
    public async Task<List<Product>> FindAll(CancellationToken ct) => await context.Products.ToListAsync(ct);

    public async Task<Product?> FindById(int id, CancellationToken ct)
    {
        return await context.Products.Where(product => product.Id == id).FirstOrDefaultAsync(ct);
    }

    public async Task<Product> Add(Product product, CancellationToken ct)
    {
        await context.Products.AddAsync(product, ct);
        await context.SaveChangesAsync(ct);
        
        return product;
    }
}