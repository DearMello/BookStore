using BookStore.Application.DTOs;

namespace BookStore.Application.Interfaces;

public interface IBookService
{
    Task<IEnumerable<BookDto>> GetAllAsync(CancellationToken ct = default);
    Task<BookDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<BookDto>> GetByCategoryAsync(Guid categoryId, CancellationToken ct = default);
    Task<BookDto> CreateAsync(CreateBookDto dto, CancellationToken ct = default);
    Task<BookDto> UpdateAsync(Guid id, UpdateBookDto dto, CancellationToken ct = default);
    Task UpdateStockAsync(Guid id, int quantity, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

public interface IAuthorService
{
    Task<IEnumerable<AuthorDto>> GetAllAsync(CancellationToken ct = default);
    Task<AuthorDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<AuthorDto> CreateAsync(CreateAuthorDto dto, CancellationToken ct = default);
}

public interface ICategoryService
{
    Task<IEnumerable<CategoryDto>> GetAllAsync(CancellationToken ct = default);
    Task<CategoryDto> CreateAsync(CreateCategoryDto dto, CancellationToken ct = default);
}
