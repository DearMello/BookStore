using BookStore.Application.DTOs;
using BookStore.Application.Interfaces;
using BookStore.Domain.Entities;
using BookStore.Domain.Interfaces;

namespace BookStore.Application.Services;

public class AuthorService : IAuthorService
{
    private readonly IUnitOfWork _uow;

    public AuthorService(IUnitOfWork uow) => _uow = uow;

    public async Task<IEnumerable<AuthorDto>> GetAllAsync(CancellationToken ct = default)
    {
        var authors = await _uow.Authors.GetAllAsync(ct);
        return authors.Select(a => new AuthorDto(a.Id, a.FullName, a.Bio, a.Books.Count));
    }

    public async Task<AuthorDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var a = await _uow.Authors.GetByIdAsync(id, ct);
        return a is null ? null : new AuthorDto(a.Id, a.FullName, a.Bio, a.Books.Count);
    }

    public async Task<AuthorDto> CreateAsync(CreateAuthorDto dto, CancellationToken ct = default)
    {
        var author = new Author(dto.FullName, dto.Bio);
        await _uow.Authors.AddAsync(author, ct);
        await _uow.SaveChangesAsync(ct);
        return new AuthorDto(author.Id, author.FullName, author.Bio, 0);
    }
}

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _uow;

    public CategoryService(IUnitOfWork uow) => _uow = uow;

    public async Task<IEnumerable<CategoryDto>> GetAllAsync(CancellationToken ct = default)
    {
        var cats = await _uow.Categories.GetAllAsync(ct);
        return cats.Select(c => new CategoryDto(c.Id, c.Name, c.Books.Count));
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto, CancellationToken ct = default)
    {
        var cat = new Category(dto.Name);
        await _uow.Categories.AddAsync(cat, ct);
        await _uow.SaveChangesAsync(ct);
        return new CategoryDto(cat.Id, cat.Name, 0);
    }
}
