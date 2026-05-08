using BookStore.Domain.Entities;

namespace BookStore.Domain.Interfaces;

public interface IAuthorRepository
{
    Task<Author?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<Author>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Author author, CancellationToken ct = default);
    void Update(Author author);
}
