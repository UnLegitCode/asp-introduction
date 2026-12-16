using asp_lesson_introduction.Models;

namespace asp_lesson_introduction.Repositories;

public interface IUserRepository
{
    Task<User?> GetUserByUsername(string username, CancellationToken ct);
    
    Task<User?> GetUserById(int id, CancellationToken ct);
    
    Task<User> InsertUser(User user, CancellationToken ct);
    
    Task<User?> UpdateUser(User user, CancellationToken ct);
}