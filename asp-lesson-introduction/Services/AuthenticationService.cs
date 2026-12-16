using System.Security.Authentication;
using System.Security.Claims;
using asp_lesson_introduction.Dto;
using asp_lesson_introduction.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace asp_lesson_introduction.Services;

public class AuthenticationService(IUserService service) : IAuthenticationService
{
    public async Task<UserDto> Register(UserRegisterDto dto, CancellationToken ct)
    {
        return await service.CreateUser(dto, ct);
    }

    public async Task Login(UserLoginDto dto, HttpContext context, CancellationToken ct)
    {
        User user;
        
        try
        {
            user = await service.FindUserByUsername(dto.Username, ct);
        }
        catch (KeyNotFoundException)
        {
            throw new AuthenticationException();
        }

        if (dto.Password != user.Password)
        {
            throw new AuthenticationException();
        }

        List<Claim> claims = [
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Role, Enum.GetName(user.Role)!)
        ];
        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

        await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);
    }

    public async Task Logout(HttpContext context, CancellationToken ct)
    {
        await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }
}