using asp_lesson_introduction.Dtos;
using asp_lesson_introduction.Models;
using asp_lesson_introduction.Services;
using Microsoft.AspNetCore.Mvc;

namespace asp_lesson_introduction.Controllers;

[ApiController]
public class BookApiController(IBookService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<BookDto>>> ListBooks([FromQuery] string? author, CancellationToken ct)
    {
        List<BookDto> books;
        
        if (author is null)
        {
            books = await service.ListBooks(ct);
        }
        else
        { 
            books = await service.ListAuthorBooks(author, ct);
        }
        
        return Ok(books);
    }
    
    
}