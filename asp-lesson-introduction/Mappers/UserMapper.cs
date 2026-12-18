using asp_lesson_introduction.Dtos.User;
using asp_lesson_introduction.Models;

namespace asp_lesson_introduction.Mappers;

public static class UserMapper
{
    public static UserDto ToDto(this User user) => new UserDto(user.Id, user.Username, Enum.GetName(user.Role)!);

    public static User ToModel(this UserRegisterDto dto) => new()
    {
        Username = dto.Username,
        Password = dto.Password
    };
}