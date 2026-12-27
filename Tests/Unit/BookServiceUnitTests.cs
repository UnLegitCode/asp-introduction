using asp_lesson_introduction;
using asp_lesson_introduction.Dtos;
using asp_lesson_introduction.Mappers;
using asp_lesson_introduction.Models;
using asp_lesson_introduction.Repositories;
using asp_lesson_introduction.Services;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Tests.Unit;

public sealed class BookServiceUnitTests : IDisposable
{
    private static readonly CancellationToken Ct = CancellationToken.None;
    private readonly Mock<IBookRepository> _bookRepository = new(MockBehavior.Strict);
    private readonly Mock<IOutputCacheStore> _outputCacheStore = new();
    private readonly ServiceProvider _serviceProvider;
    private readonly IBookService _bookService;

    public BookServiceUnitTests()
    {
        var serviceCollection = new ServiceCollection();

        serviceCollection.AddLogging();
        serviceCollection.AddHybridCache();

        _serviceProvider = serviceCollection.BuildServiceProvider();
        _bookService = new BookService(
            _bookRepository.Object,
            _serviceProvider.GetRequiredService<HybridCache>(),
            NullLogger<BookService>.Instance,
            _outputCacheStore.Object
        );
    }

    [Fact]
    public async Task ListBooks_MapsAndCachesTheList()
    {
        List<Book> bookList =
        [
            new() { Id = 1, Author = "John Doe", Title = "Book 1" },
            new() { Id = 2, Author = "Robert Martin", Title = "Clean Code" }
        ];
        _bookRepository
            .Setup(repository => repository.FindAll(Ct))
            .ReturnsAsync(bookList);
        var expected = bookList.ToDto();
        
        Assert.Equal(expected, await _bookService.ListBooks(Ct));
        Assert.Equal(expected, await _bookService.ListBooks(Ct));
        
        _bookRepository.Verify(repository => repository.FindAll(Ct), Times.Once);
    }

    [Theory]
    [InlineData("Robert Martin", 1)]
    [InlineData("unknown", 0)]
    public async Task ListAuthorBooks_MatchStringIgnoringCase(string author, int expectedCount)
    {
        List<Book> bookList =
        [
            new() { Id = 1, Author = "John Doe", Title = "Book 1" },
            new() { Id = 2, Author = "Robert Martin", Title = "Clean Code" }
        ];
        _bookRepository
            .Setup(repository => repository.FindAll(Ct))
            .ReturnsAsync(bookList);

        var result = await _bookService.ListAuthorBooks(author, Ct);
        
        Assert.Equal(expectedCount, result.Count);
    }

    [Fact]
    public async Task GetBookById_MapsAndCachesTheBook()
    {
        Book book = new() { Id = 1, Author = "John Doe", Title = "Book 1" };
        _bookRepository
            .Setup(repository => repository.FindById(book.Id, Ct))
            .ReturnsAsync(book);
        var expected = book.ToDto();
        
        Assert.Equal(expected, await _bookService.GetBookById(book.Id, Ct));
        Assert.Equal(expected, await _bookService.GetBookById(book.Id, Ct));
        
        _bookRepository.Verify(repository => repository.FindById(book.Id, Ct), Times.Once);
    }

    [Fact]
    public async Task GetBookById_MissingBookThrows()
    {
        _bookRepository
            .Setup(repository => repository.FindById(It.IsAny<int>(), Ct))
            .ReturnsAsync((Book?) null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _bookService.GetBookById(It.IsAny<int>(), Ct));
    }

    [Fact]
    public async Task CreateBook_ReturnAssignedIdAndInvalidatesCaches()
    {
        var bookCreateDto = new BookCreateDto("Clean Code", "Robert Martin");
        var insertCandidate = bookCreateDto.ToModel();
        var savedBook = new Book
        {
            Id = 1,
            Author = insertCandidate.Author,
            Title = insertCandidate.Title
        };
        var expected = savedBook.ToDto();

        _bookRepository
            .SetupSequence(repository => repository.FindAll(Ct))
            .ReturnsAsync([])
            .ReturnsAsync([savedBook]);
        _bookRepository
            .Setup(repository => repository.Insert(
                It.Is<Book>(
                    book => book.Id == 0 && book.Title == bookCreateDto.Title && book.Author == bookCreateDto.Author
                ), Ct
            ))
            .ReturnsAsync(savedBook)
            .Verifiable(Times.Once);
        
        Assert.Empty(await _bookService.ListBooks(Ct));
        
        var result = await _bookService.CreateBook(bookCreateDto, Ct);
        
        Assert.Equal(expected, result);
        Assert.Equal(expected, Assert.Single(await _bookService.ListBooks(Ct)));
        
        _bookRepository.Verify();
        _outputCacheStore.Verify(store => store.EvictByTagAsync(Keys.BookListPolicyTag, Ct), Times.Once);
    }

    [Fact]
    public async Task UpdateBook_UpdatesBookAndInvalidatesCaches()
    {
        var original = new Book { Id = 1, Author = "John Doe", Title = "Original Book" };
        var updated = new Book { Id = original.Id, Author = original.Author, Title = "Updated Book" };
        
        _bookRepository
            .Setup(repository => repository.Update(It.Is<Book>(
                book => book.Id == updated.Id && book.Author == updated.Author && book.Title == updated.Title
            ), Ct))
            .ReturnsAsync(updated);
        _bookRepository
            .SetupSequence(repository => repository.FindById(original.Id, Ct))
            .ReturnsAsync(original)
            .ReturnsAsync(updated);
        
        Assert.Equal(original.Title, (await _bookService.GetBookById(original.Id, Ct)).Title);
        
        var expected = updated.ToDto();
        
        Assert.Equal(expected, await _bookService.UpdateBook(updated.ToDto(), Ct));
        Assert.Equal(updated.Title, (await _bookService.GetBookById(original.Id, Ct)).Title);
        
        _outputCacheStore.Verify(store => store.EvictByTagAsync(Keys.BookListPolicyTag, Ct), Times.Once);
    }

    [Fact]
    public async Task UpdateBook_MissingBookThrows()
    {
        _bookRepository
            .Setup(repository => repository.Update(It.IsAny<Book>(), Ct))
            .ReturnsAsync((Book?) null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _bookService.UpdateBook(new BookDto(1, "", ""), Ct));
        _outputCacheStore.VerifyNoOtherCalls();
    }
    
    [Fact]
    public async Task DeleteBook_DeletesBookAndInvalidatesCaches()
    {
        const int bookId = 1;
        _bookRepository
            .Setup(repository => repository.DeleteById(bookId, Ct))
            .ReturnsAsync(true);

        Assert.True(await _bookService.DeleteBook(bookId, Ct));
        
        _bookRepository.Verify(repository => repository.DeleteById(bookId, Ct), Times.Once);
        _outputCacheStore.Verify(store => store.EvictByTagAsync(Keys.BookListPolicyTag, Ct), Times.Once);
    }
    
    [Fact]
    public async Task DeleteBook_MissingBookReturnsFalse()
    {
        const int bookId = 1;
        _bookRepository.Setup(repository => repository.DeleteById(bookId, Ct)).ReturnsAsync(false);
        
        Assert.False(await _bookService.DeleteBook(bookId, Ct));
        
        _outputCacheStore.VerifyNoOtherCalls();
    }

    public void Dispose() => _serviceProvider.Dispose();
}