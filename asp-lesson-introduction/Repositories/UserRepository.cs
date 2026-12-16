using asp_lesson_introduction.Db;
using asp_lesson_introduction.Models;
using Microsoft.EntityFrameworkCore;

namespace asp_lesson_introduction.Repositories;

public class UserRepository(AppDbContext context) : IUserRepository
{
    public async Task<User?> GetUserByUsername(string username, CancellationToken ct)
    {
        return await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Username == username, cancellationToken: ct);
    }

    public async Task<User?> GetUserById(int id, CancellationToken ct)
    {
        return await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Id == id, cancellationToken: ct);
    }

    public async Task<User> InsertUser(User user, CancellationToken ct)
    {
        await context.Users.AddAsync(user, ct);
        await context.SaveChangesAsync(ct);
        
        return user;
    }

    public async Task<User?> UpdateUser(User user, CancellationToken ct)
    {
        try
        {
            context.Users.Update(user);
            await context.SaveChangesAsync(ct);

            return user;
        }
        catch (DbUpdateException)
        {
            return null;
        }
    }
}