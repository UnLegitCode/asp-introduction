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
        
        Assert.Equal(books, Assert.IsType<OkObjectResult>(result.Result).Value);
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

        Assert.Equal(books, Assert.IsType<OkObjectResult>(result.Result).Value);
    }
    
    [Fact]
    public async Task Details_ReturnsBookDetails()
    {
        BookDto book = new(1, "Clean Code", "Robert Martin");

        _bookServiceMock
            .Setup(bookService => bookService.GetBookById(It.IsAny<int>(), Ct))
            .ReturnsAsync(book);
    
        var result =  await _controller.Details(1, Ct);
    
        Assert.Equal(book, Assert.IsType<OkObjectResult>(result.Result!).Value);
    }

    [Fact]
    public async Task Details_ReturnsNotFound()
    {
        _bookServiceMock
            .Setup(bookService => bookService.GetBookById(It.IsAny<int>(), Ct))
            .ThrowsAsync(new KeyNotFoundException());
    
        var result =  await _controller.Details(1, Ct);

        Assert.IsType<NotFoundResult>(result.Result!);
    }
    
    [Fact]
    public async Task CreateBook_ReturnsCreatedBook()
    {
        BookCreateDto dto = new("Clean Code", "Robert Martin");
        BookDto book = new(1, "Clean Code", "Robert Martin");
        
        _bookServiceMock .Setup(service => service.CreateBook(dto, Ct)) .ReturnsAsync(book);
        
        var result = await _controller.CreateBook(dto, Ct);
        
        Assert.Equal(book, Assert.IsType<CreatedAtActionResult>(result).Value);
    }

    [Fact]
    public async Task UpdateBook_ReturnsUpdatedBook()
    {
        BookDto book = new(1, "Clean Code", "Robert Martin");
        
        _bookServiceMock.Setup(service => service.UpdateBook(book, Ct)) .ReturnsAsync(book);
        
        var result = await _controller.UpdateBook(book, Ct);
        
        Assert.Equal(book, Assert.IsType<OkObjectResult>(result.Result).Value);
    }

    [Fact]
    public async Task UpdateBook_ReturnsNotFound()
    {
        BookDto book = new(1, "Clean Code", "Robert Martin");
        
        _bookServiceMock.Setup(service => service.UpdateBook(book, Ct)).ThrowsAsync(new KeyNotFoundException());
        
        var result = await _controller.UpdateBook(book, Ct);
        
        Assert.IsType<NotFoundResult>(result.Result);
    }
    
    [Fact]
    public async Task DeleteBook_ReturnsNoContent()
    {
        const int id = 1;
        
        _bookServiceMock.Setup(service => service.DeleteBook(id, Ct)).ReturnsAsync(true);
        
        var result = await _controller.DeleteBook(id, Ct);
        
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteBook_ReturnsNotFound()
    {
        const int id = 1;
        
        _bookServiceMock.Setup(service => service.DeleteBook(id, Ct)) .ReturnsAsync(false);
        
        var result = await _controller.DeleteBook(id, Ct);
        
        Assert.IsType<NotFoundResult>(result);
    }
}