using System.Security.Authentication;
using asp_lesson_introduction.Dto;
using asp_lesson_introduction.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace asp_lesson_introduction.Controllers;

[Route("auth")]
public class AuthenticationController(IAuthenticationService service) : Controller
{
    [HttpGet("register")]
    public IActionResult RegisterPage()
    {
        return View("RegisterView", new UserRegisterDto(string.Empty, string.Empty));
    }
    
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromForm] UserRegisterDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View("RegisterView", dto);
        }

        await service.Register(dto, ct);
        
        return RedirectToAction(nameof(LoginPage));
    }

    [HttpGet("login")]
    public IActionResult LoginPage()
    {
        return View("LoginView", new UserLoginDto( string.Empty, string.Empty, null));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromForm] UserLoginDto dto, [FromQuery] string? returnUrl, CancellationToken ct
    ) {
        if (!ModelState.IsValid)
        {
            return View("LoginView", dto);
        }

        try
        {
            await service.Login(dto, HttpContext, ct);
        }
        catch (AuthenticationException)
        {
            return View(
                "LoginView",
                new UserLoginDto(string.Empty, string.Empty, "Неверный логин или пароль")
            );
        }

        return Redirect(returnUrl ?? "/");
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        await service.Logout(HttpContext, ct);
        
        return RedirectToAction(nameof(LoginPage));
    }
}