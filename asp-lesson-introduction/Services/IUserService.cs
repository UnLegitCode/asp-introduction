using asp_lesson_introduction.Dto;
using asp_lesson_introduction.Models;

namespace asp_lesson_introduction.Services;

public interface IUserService
{
    Task<User> FindUserByUsername(string username, CancellationToken ct);
    
    Task<UserDto> FindUserById(int id, CancellationToken ct);
    
    Task<UserDto> CreateUser(UserRegisterDto dto, CancellationToken ct);
    
    Task<UserDto> UpdateUser(int userId, UserUpdateDto dto, CancellationToken ct);
}