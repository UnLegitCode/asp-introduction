using System.Security.Claims;
using asp_lesson_introduction.Dtos.User;

namespace asp_lesson_introduction.Services;

public interface IAuthenticationService
{
    Task<UserDto> RegisterUser(UserRegisterDto dto, CancellationToken ct);

    Task<TokenDto> GenerateAccessToken(UserLoginDto dto, CancellationToken ct);

    Task<ClaimsPrincipal> GenerateMvcAuthenticationPrincipal(UserLoginDto dto, CancellationToken ct);
}