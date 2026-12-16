using System.Security.Claims;
using asp_lesson_introduction.Dto;

namespace asp_lesson_introduction.Services;

public interface IAuthenticationService
{
    Task<UserDto> Register(UserRegisterDto dto, CancellationToken ct);
    
    Task Login(UserLoginDto dto, HttpContext context, CancellationToken ct);
    
    Task Logout(HttpContext context, CancellationToken ct);
}