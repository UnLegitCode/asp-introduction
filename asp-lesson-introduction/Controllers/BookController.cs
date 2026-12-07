using asp_lesson_introduction.Services;
using Microsoft.AspNetCore.Mvc;

namespace asp_lesson_introduction.Controllers;

[Route("books")]
public class BookController(IBookService service) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var books = await service.ListBooks(ct);
        
        return View("BookListView", books);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct)
    {
        try
        {
            var book = await service.GetBookById(id, ct);

            return View("BookDetailsView", book);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}