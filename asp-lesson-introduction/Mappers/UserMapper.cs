using asp_lesson_introduction.DTOs;
using asp_lesson_introduction.Models;

namespace asp_lesson_introduction.Mappers;

public class UserMapper
{
    // преобразование модели данных в DTO
    public UserDto ModelToDto(User user) => new(user.Id, user.Name, user.Age);
    
    // преобразование списка моделей данных в список DTO
    public List<UserDto> ModelToDto(List<User> users) => [.. users.Select(ModelToDto)];

    // преобразование DTO в модель данных
    public User DtoToModel(UserDto dto) => new User
    {
        Id = dto.Id,
        Name = dto.Name,
        Age = dto.Age
    };
}