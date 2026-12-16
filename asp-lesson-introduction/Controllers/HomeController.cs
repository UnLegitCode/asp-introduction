using System.Security.Claims;
using asp_lesson_introduction.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace asp_lesson_introduction.Controllers;

public class HomeController(IUserService service) : Controller
{
    [Authorize]
    [HttpGet("/")]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var userId = int.Parse(HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await service.FindUserById(userId, ct);
        
        return View("IndexView", user);
    }

    [Authorize]
    [HttpGet("/about")]
    public IActionResult About()
    {
        return View("AboutView");
    }
}