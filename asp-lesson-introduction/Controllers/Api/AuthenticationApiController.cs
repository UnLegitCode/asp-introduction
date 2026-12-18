using System.Security.Authentication;
using asp_lesson_introduction.Dtos.User;
using asp_lesson_introduction.Exceptions;
using asp_lesson_introduction.Services;
using Microsoft.AspNetCore.Mvc;

namespace asp_lesson_introduction.Controllers.Api;

[ApiController]
[Route("api/auth")]
public class AuthenticationApiController(IAuthenticationService service) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(UserRegisterDto dto, CancellationToken ct)
    {
        try
        {
            var userDto = await service.RegisterUser(dto, ct);
            
            return Ok(userDto);
        }
        catch (ConflictException exception)
        {
            return Conflict(exception.Message);
        }
    }
    
    [HttpPost("login")]
    public async Task<IActionResult> Login(UserLoginDto dto, CancellationToken ct)
    {
        try
        {
            var tokenDto = await service.LoginUser(dto, ct);

            return Ok(tokenDto);
        }
        catch (AuthenticationException exception)
        {
            return Unauthorized(exception.Message);
        }
    }
}