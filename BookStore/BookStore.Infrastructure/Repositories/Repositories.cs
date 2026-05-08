using BookStore.Domain.Entities;
using BookStore.Domain.Interfaces;
using BookStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure.Repositories;

public class BookRepository : IBookRepository
{
    private readonly AppDbContext _ctx;

    public BookRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<Book?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _ctx.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .FirstOrDefaultAsync(b => b.Id == id, ct);

    public async Task<Book?> GetByIsbnAsync(string isbn, CancellationToken ct = default)
        => await _ctx.Books.FirstOrDefaultAsync(b => b.ISBN == isbn, ct);

    public async Task<IEnumerable<Book>> GetAllAsync(CancellationToken ct = default)
        => await _ctx.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .ToListAsync(ct);

    public async Task<IEnumerable<Book>> GetByCategoryAsync(Guid categoryId, CancellationToken ct = default)
        => await _ctx.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .Where(b => b.CategoryId == categoryId)
            .ToListAsync(ct);

    public async Task AddAsync(Book book, CancellationToken ct = default)
        => await _ctx.Books.AddAsync(book, ct);

    public void Update(Book book) => _ctx.Books.Update(book);
    public void Delete(Book book) => _ctx.Books.Remove(book);
}

public class AuthorRepository : IAuthorRepository
{
    private readonly AppDbContext _ctx;

    public AuthorRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<Author?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _ctx.Authors.Include(a => a.Books).FirstOrDefaultAsync(a => a.Id == id, ct);

    public async Task<IEnumerable<Author>> GetAllAsync(CancellationToken ct = default)
        => await _ctx.Authors.Include(a => a.Books).ToListAsync(ct);

    public async Task AddAsync(Author author, CancellationToken ct = default)
        => await _ctx.Authors.AddAsync(author, ct);

    public void Update(Author author) => _ctx.Authors.Update(author);
}

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _ctx;

    public CategoryRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<Category?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _ctx.Categories.Include(c => c.Books).FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<IEnumerable<Category>> GetAllAsync(CancellationToken ct = default)
        => await _ctx.Categories.Include(c => c.Books).ToListAsync(ct);

    public async Task AddAsync(Category category, CancellationToken ct = default)
        => await _ctx.Categories.AddAsync(category, ct);
}
