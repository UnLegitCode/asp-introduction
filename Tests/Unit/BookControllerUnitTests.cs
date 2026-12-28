using asp_lesson_introduction.Controllers.Mvc;
using asp_lesson_introduction.Dtos;
using asp_lesson_introduction.Services;
using asp_lesson_introduction.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Tests.Unit;

public class BookControllerUnitTests
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    private readonly Mock<IBookService> _bookServiceMock = new(MockBehavior.Strict);
    private readonly BookController _controller;

    public BookControllerUnitTests()
    {
        _controller = new BookController(_bookServiceMock.Object);
    }

    [Fact]
    public async Task Index_ReturnsAllBooksView()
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

        var result = await _controller.Index(null, Ct);

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<BookListViewModel>(viewResult.Model);

        Assert.Null(model.Author);
        Assert.Equal(books, model.Books);
    }

    [Fact]
    public async Task Index_ReturnAuthorBooksView()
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

        var result = await _controller.Index(author, Ct);

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<BookListViewModel>(viewResult.Model);

        Assert.Equal(author, model.Author);
        Assert.Equal(books, model.Books);
    }

    [Fact]
    public async Task Details_ReturnsBookDetails()
    {
        BookDto book = new(1, "Clean Code", "Robert Martin");

        _bookServiceMock
            .Setup(bookService => bookService.GetBookById(It.IsAny<int>(), Ct))
            .ReturnsAsync(book);

        var result = await _controller.Details(1, Ct);

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<BookDto>(viewResult.Model);

        Assert.Equal(book, model);
    }

    [Fact]
    public async Task Details_ReturnsNotFound()
    {
        _bookServiceMock
            .Setup(bookService => bookService.GetBookById(It.IsAny<int>(), Ct))
            .ThrowsAsync(new KeyNotFoundException());

        var result = await _controller.Details(1, Ct);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void CreatePage_ReturnCreationFormView()
    {
        var result = _controller.CreatePage();

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<BookCreateDto>(viewResult.Model);

        Assert.Empty(model.Author);
        Assert.Empty(model.Title);
    }

    [Fact]
    public async Task Create_CreatesBookAndRedirectsToBookList()
    {
        var dto = new BookCreateDto("Clean Code", "Robert Martin");
        var bookDto = new BookDto(1, dto.Title, dto.Author);

        _bookServiceMock
            .Setup(service => service.CreateBook(dto, Ct))
            .ReturnsAsync(bookDto);

        var result = await _controller.Create(dto, Ct);

        var redirectResult = Assert.IsType<RedirectToActionResult>(result);

        Assert.Equal(nameof(BookController.Index), redirectResult.ActionName);
    }

    [Fact]
    public async Task EditPage_ReturnEditFormView()
    {
        var book = new BookDto(1, "Clean Code", "Robert Martin");

        _bookServiceMock
            .Setup(bookService => bookService.GetBookById(book.Id, Ct))
            .ReturnsAsync(book);

        var result = await _controller.EditPage(1, Ct);

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<BookDto>(viewResult.Model);

        Assert.Equal(book, model);
    }

    [Fact]
    public async Task EditPage_ReturnsNotFound()
    {
        _bookServiceMock
            .Setup(bookService => bookService.GetBookById(It.IsAny<int>(), Ct))
            .ThrowsAsync(new KeyNotFoundException());

        var result = await _controller.EditPage(1, Ct);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Edit_ReturnsBadRequest()
    {
        const int id = 2;
        var book = new BookDto(1, "Clean Code", "Robert Martin");

        var result = await _controller.Edit(id, book, Ct);

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task Edit_ReturnsNotFound()
    {
        var book = new BookDto(1, "Clean Code", "Robert Martin");

        _bookServiceMock
            .Setup(bookService => bookService.UpdateBook(It.IsAny<BookDto>(), Ct))
            .ThrowsAsync(new KeyNotFoundException());

        var result = await _controller.Edit(book.Id, book, Ct);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Edit_UpdatesBookAndRedirectsToBookList()
    {
        var book = new BookDto(1, "Clean Code", "Robert Martin");

        _bookServiceMock
            .Setup(bookService => bookService.UpdateBook(book, Ct))
            .ReturnsAsync(book);

        var result = await _controller.Edit(book.Id, book, Ct);

        var redirectResult = Assert.IsType<RedirectToActionResult>(result);

        Assert.Equal(nameof(BookController.Index), redirectResult.ActionName);
    }

    [Fact]
    public async Task Delete_DeletesBookAndRedirectsToBookList()
    {
        const int id = 1;

        _bookServiceMock
            .Setup(bookService => bookService.DeleteBook(id, Ct))
            .ReturnsAsync(true);

        var result = await _controller.Delete(id, Ct);

        var redirectResult = Assert.IsType<RedirectToActionResult>(result);

        Assert.Equal(nameof(BookController.Index), redirectResult.ActionName);
    }
}