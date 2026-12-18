using asp_lesson_introduction.Dtos.User;

namespace asp_lesson_introduction.Services;

public interface IAuthenticationService
{
    Task<UserDto> RegisterUser(UserRegisterDto dto, CancellationToken ct);

    Task<TokenDto> LoginUser(UserLoginDto dto, CancellationToken ct);
}