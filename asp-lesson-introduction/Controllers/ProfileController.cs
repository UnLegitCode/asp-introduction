using asp_lesson_introduction.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace asp_lesson_introduction.Controllers;

[Route("profile")]
public class ProfileController : Controller
{
    [HttpGet("details")]
    public IActionResult Details()
    {
        var model = new ProfileDetailsViewModel(Guid.NewGuid(), "Vasiliy", 30);
        
        return View(model);
    }
}