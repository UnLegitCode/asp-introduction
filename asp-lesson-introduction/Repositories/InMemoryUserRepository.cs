using asp_lesson_introduction.Models;

namespace asp_lesson_introduction.Repositories;

public class InMemoryUserRepository : IUserRepository
{
    private readonly Dictionary<Guid, User> _users = new();
    
    public List<User> FindAll() => [.. _users.Values];

    public User? FindById(Guid id) => _users.GetValueOrDefault(id);

    public User Save(User user)
    {
        if (user.Id == Guid.Empty)
        {
            user.Id = Guid.NewGuid();
        }
        
        _users[user.Id] = user;

        return user;
    }

    public void DeleteById(Guid id) => _users.Remove(id);

    public bool ExistsById(Guid id) => _users.ContainsKey(id);
}