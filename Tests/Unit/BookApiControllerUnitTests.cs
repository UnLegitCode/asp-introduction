using asp_lesson_introduction.Controllers.Api;
using asp_lesson_introduction.Dtos;
using asp_lesson_introduction.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Tests.Unit;

public class BookApiControllerUnitTests
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    private readonly Mock<IBookService> _bookServiceMock = new(MockBehavior.Strict);
    private readonly BookApiController _controller;

    public BookApiControllerUnitTests()
    {
        _controller = new BookApiController(_bookServiceMock.Object);
    }

    [Fact]
    public async Task ListBooks_ReturnsAllBooks()
    {
        List<BookDto> books =
        [
            new(1, "Clean Code", "Robert Martin"),
            new(2, "Atomic Habits", "James Clear"),
            new(3, "Clean Architecture", "Robert Martin"),
        ];
        
        _bookServiceMock
            .Setup(service => service.ListBooks(Ct))
            .ReturnsAsync(books);
        
        var result = await _controller.ListBooks(null, Ct);
        
        Assert.Equal(books, Assert.IsType<OkObjectResult>(result.Result!).Value);
    }

    [Fact]
    public async Task ListBooks_ReturnAuthorBooks()
    {
        List<BookDto> books =
        [
            new(1, "Clean Code", "Robert Martin"),
            new(3, "Clean Architecture", "Robert Martin"),
        ];
        const string author = "Robert Martin";
        
        _bookServiceMock
            .Setup(service => service.ListAuthorBooks(author, Ct))
            .ReturnsAsync(books);
        
        var result = await _controller.ListBooks(author, Ct);
        
        Assert.Equal(books, Assert.IsType<OkObjectResult>(result.Result!).Value);
    }
}