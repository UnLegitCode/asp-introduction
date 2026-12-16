using asp_lesson_introduction.Dto;
using asp_lesson_introduction.Models;

namespace asp_lesson_introduction.Mappers;

public static class UserMapper
{
    public static User ToModel(this UserRegisterDto dto) => new()
    {
        Username = dto.Username,
        Password = dto.Password
    };
    
    public static User ToModel(this UserUpdateDto dto, int id) => new()
    {
        Id = id,
        Username = dto.Username,
        Password = dto.Password
    };

    public static UserDto ToDto(this User model) => new(model.Id, model.Username, Enum.GetName(model.Role)!);
}