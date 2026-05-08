using BookStore.Application.DTOs;
using BookStore.Application.Interfaces;
using BookStore.Domain.Entities;
using BookStore.Domain.Interfaces;

namespace BookStore.Application.Services;

public class BookService : IBookService
{
    private readonly IUnitOfWork _uow;

    public BookService(IUnitOfWork uow) => _uow = uow;

    public async Task<IEnumerable<BookDto>> GetAllAsync(CancellationToken ct = default)
    {
        var books = await _uow.Books.GetAllAsync(ct);
        return books.Select(MapToDto);
    }

    public async Task<BookDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var book = await _uow.Books.GetByIdAsync(id, ct);
        return book is null ? null : MapToDto(book);
    }

    public async Task<IEnumerable<BookDto>> GetByCategoryAsync(Guid categoryId, CancellationToken ct = default)
    {
        var books = await _uow.Books.GetByCategoryAsync(categoryId, ct);
        return books.Select(MapToDto);
    }

    public async Task<BookDto> CreateAsync(CreateBookDto dto, CancellationToken ct = default)
    {
        var existing = await _uow.Books.GetByIsbnAsync(dto.ISBN, ct);
        if (existing is not null)
            throw new InvalidOperationException($"Book with ISBN '{dto.ISBN}' already exists.");

        var book = new Book(dto.Title, dto.ISBN, dto.Price, dto.Stock, dto.AuthorId, dto.CategoryId);
        await _uow.Books.AddAsync(book, ct);
        await _uow.SaveChangesAsync(ct);

        var created = await _uow.Books.GetByIdAsync(book.Id, ct);
        return MapToDto(created!);
    }

    public async Task<BookDto> UpdateAsync(Guid id, UpdateBookDto dto, CancellationToken ct = default)
    {
        var book = await _uow.Books.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Book {id} not found.");

        book.Update(dto.Title, dto.Price, dto.CategoryId);
        _uow.Books.Update(book);
        await _uow.SaveChangesAsync(ct);

        var updated = await _uow.Books.GetByIdAsync(id, ct);
        return MapToDto(updated!);
    }

    public async Task UpdateStockAsync(Guid id, int quantity, CancellationToken ct = default)
    {
        var book = await _uow.Books.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Book {id} not found.");

        book.UpdateStock(quantity);
        _uow.Books.Update(book);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var book = await _uow.Books.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Book {id} not found.");

        _uow.Books.Delete(book);
        await _uow.SaveChangesAsync(ct);
    }

    private static BookDto MapToDto(Book b) => new(
        b.Id, b.Title, b.ISBN, b.Price, b.Stock,
        b.Status.ToString(),
        b.Author?.FullName ?? "Unknown",
        b.Category?.Name ?? "Unknown",
        b.CreatedAt
    );
}
