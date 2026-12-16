using asp_lesson_introduction.Dto;
using asp_lesson_introduction.Mappers;
using asp_lesson_introduction.Models;
using asp_lesson_introduction.Repositories;

namespace asp_lesson_introduction.Services;

public class UserService(IUserRepository repository) : IUserService
{
    public async Task<User> FindUserByUsername(string username, CancellationToken ct)
    {
        var user = await repository.GetUserByUsername(username, ct);
        
        return user ?? throw new KeyNotFoundException("User not found");
    }

    public async Task<UserDto> FindUserById(int id, CancellationToken ct)
    {
        var user = await repository.GetUserById(id, ct);
        
        return (user ?? throw new KeyNotFoundException("User not found")).ToDto();
    }

    public async Task<UserDto> CreateUser(UserRegisterDto dto, CancellationToken ct)
    {
        var user = await repository.InsertUser(dto.ToModel(), ct);

        return user.ToDto();
    }

    public async Task<UserDto> UpdateUser(int userId, UserUpdateDto dto, CancellationToken ct)
    {
        var user = await repository.UpdateUser(dto.ToModel(userId), ct);

        return (user ?? throw new KeyNotFoundException("User not found")).ToDto();
    }
}