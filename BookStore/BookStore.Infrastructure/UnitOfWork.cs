using BookStore.Domain.Interfaces;
using BookStore.Infrastructure.Data;
using BookStore.Infrastructure.Repositories;

namespace BookStore.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _ctx;

    public IBookRepository Books { get; }
    public IAuthorRepository Authors { get; }
    public ICategoryRepository Categories { get; }

    public UnitOfWork(AppDbContext ctx)
    {
        _ctx = ctx;
        Books = new BookRepository(ctx);
        Authors = new AuthorRepository(ctx);
        Categories = new CategoryRepository(ctx);
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _ctx.SaveChangesAsync(ct);
}
