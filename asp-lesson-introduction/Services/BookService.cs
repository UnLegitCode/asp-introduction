using asp_lesson_introduction.Dtos;
using asp_lesson_introduction.Mappers;
using asp_lesson_introduction.Repositories;
using Microsoft.Extensions.Caching.Hybrid;

namespace asp_lesson_introduction.Services;

public class BookService(IBookRepository repository, HybridCache cache) : IBookService
{
    public async Task<List<BookDto>> ListBooks(CancellationToken ct)
    {
        var books = await repository.FindAll(ct);

        return books.ToDto();
    }

    public async Task<BookDto> GetBookById(int id, CancellationToken ct)
    {
        var book = await repository.FindById(id, ct);

        return book is null ? throw new KeyNotFoundException($"Book with id '{id}' not found") : book.ToDto();
    }

    public async Task<List<BookDto>> ListAuthorBooks(string author, CancellationToken ct)
    {
        var books = await repository.FindByAuthor(author, ct);

        return books.ToDto();
    }

    public async Task<BookDto> CreateBook(BookCreateDto dto, CancellationToken ct)
    {
        var book = await repository.Insert(dto.ToModel(), ct);
        
        return book.ToDto();
    }

    public async Task<BookDto> UpdateBook(BookDto dto, CancellationToken ct)
    {
        var book = await repository.Update(dto.ToModel(), ct);
        
        return book?.ToDto() ?? throw new KeyNotFoundException($"Book with id '{dto.Id}' not found");
    }

    public async Task DeleteBook(int id, CancellationToken ct) => await repository.DeleteById(id, ct);
}