using BookStore.Domain.Entities;

namespace BookStore.Domain.Interfaces;

public interface IBookRepository
{
    Task<Book?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Book?> GetByIsbnAsync(string isbn, CancellationToken ct = default);
    Task<IEnumerable<Book>> GetAllAsync(CancellationToken ct = default);
    Task<IEnumerable<Book>> GetByCategoryAsync(Guid categoryId, CancellationToken ct = default);
    Task AddAsync(Book book, CancellationToken ct = default);
    void Update(Book book);
    void Delete(Book book);
}
