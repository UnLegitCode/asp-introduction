using asp_lesson_introduction.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace asp_lesson_introduction.Controllers;

public class HomeController : Controller
{
    [HttpGet("/home")] 
    public IActionResult Home()
    {
        var model = new HomeViewModel("Hello PV524!", DateTime.Now.ToLongTimeString());
        
        return View(model);
    }
}