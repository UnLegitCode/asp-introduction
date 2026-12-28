using asp_lesson_introduction.Db;
using asp_lesson_introduction.Dtos;
using asp_lesson_introduction.Mappers;
using asp_lesson_introduction.Models;
using asp_lesson_introduction.Repositories;
using asp_lesson_introduction.Services;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Tests.Integration;

public class BookServiceIntegrationTests : IDisposable
{
    private static readonly CancellationToken Ct = CancellationToken.None;
    
    private readonly ServiceProvider _serviceProvider;
    private readonly IServiceScope _scope;
    private readonly AppDbContext _dbContext;
    private readonly IBookRepository _repository;
    private readonly IBookService _service;
    private readonly IOutputCacheStore _outputCacheStore;

    public BookServiceIntegrationTests()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase(
            Guid.NewGuid().ToString()
        ));
        services.AddHybridCache();
        services.AddOutputCache();
        services.AddScoped<IBookRepository, EfBookRepository>();
        services.AddScoped<IBookService, BookService>();
        
        _serviceProvider = services.BuildServiceProvider();
        _scope = _serviceProvider.CreateScope();
        _dbContext = _scope.ServiceProvider.GetRequiredService<AppDbContext>();
        _repository = _scope.ServiceProvider.GetRequiredService<IBookRepository>();
        _service = _scope.ServiceProvider.GetRequiredService<IBookService>();
        _outputCacheStore = _scope.ServiceProvider.GetRequiredService<IOutputCacheStore>();
        
        _dbContext.Database.EnsureCreated();
    }

    [Fact]
    public async Task ListBooks_ReturnsBookList()
    {
        var books = await Setup();
        var expected = books.ToDto();
        
        var result = await _service.ListBooks(Ct);
        
        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task ListAuthorBooks_ReturnsAuthorBookList()
    {
        var books = await Setup();
        const string author = "Robert Martin";
        var expected = books
            .Where(book => book.Author == author)
            .ToList()
            .ToDto();
        
        var result = await _service.ListAuthorBooks(author, Ct);
        
        Assert.Equal(expected, result);
    }
    
    [Fact]
    public async Task GetBookById_ReturnsBook()
    {
        var books = await Setup();
        const int bookId = 1;
        var expected = books.FirstOrDefault(b => b.Id == bookId)!.ToDto();

        var result = await _service.GetBookById(bookId, Ct);
    
        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task GetBookById_MissingBookThrows()
    {
        await Setup();

        const int bookId = 4;

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.GetBookById(bookId, Ct));
    }
    
    [Fact]
    public async Task CreateBook_ReturnsCreatedBook()
    {
        var bookCreateDto = new BookCreateDto("New Book", "Some Author");
    
        Assert.Empty(await _repository.FindAll(Ct));
    
        var result = await _service.CreateBook(bookCreateDto, Ct);
    
        Assert.Equal(bookCreateDto.Author, result.Author);
        Assert.Equal(bookCreateDto.Title, result.Title);
    }

    [Fact]
    public async Task UpdateBook_ReturnsUpdatedBookAndInvalidateCaches()
    {
        var books = await Setup();
        var target = books.First();
        var expected = new BookDto(target.Id, "Updated Book", "Updated Author");

        var result = await _service.UpdateBook(expected, Ct);
        
        var updatedBook = await _repository.FindById(target.Id, Ct);
        var updatedBookDto = updatedBook?.ToDto();
        
        Assert.Equal(expected, result);
        Assert.Equal(expected, updatedBookDto);
    }

    [Fact]
    public async Task UpdateBook_MissingBookThrows()
    {
        var books = await Setup();
        var expected = new BookDto(books.Last().Id + 1, "Updated Book", "Updated Author");
        
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.UpdateBook(expected, Ct));
    }

    [Fact]
    public async Task DeleteBook_DeletesBookAndInvalidateCaches()
    {
        var books = await Setup();
        var target = books.First();

        var result = await _service.DeleteBook(target.Id, Ct);
        
        var updatedBook = await _repository.FindById(target.Id, Ct);
        
        Assert.True(result);
        Assert.Null(updatedBook);
    }

    [Fact]
    public async Task DeleteBook_MissingBookReturnsFalse()
    {
        var books = await Setup();
        var id = books.Last().Id + 1;
        
        var result = await _service.DeleteBook(id, Ct);
        
        Assert.False(result);
    }

    private async Task<List<Book>> Setup()
    {
        List<Book> books =
        [
            new() { Id = 1, Title = "The Dark Knight", Author = "J.R.R. Tolkien", },
            new() { Id = 2, Title = "Clean Code", Author = "Robert Martin", },
            new() { Id = 3, Title = "Clean Architecture", Author = "Robert Martin", }
        ];
    
        foreach (var book in books)
        {
            await _repository.Insert(book, Ct);
        }
        
        _dbContext.ChangeTracker.Clear();

        return books;
    }
    
    public void Dispose()
    {
        _scope.Dispose();
        _serviceProvider.Dispose();
    }
}