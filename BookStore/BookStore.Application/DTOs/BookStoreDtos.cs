namespace BookStore.Application.DTOs;

public record CreateBookDto(
    string Title,
    string ISBN,
    decimal Price,
    int Stock,
    Guid AuthorId,
    Guid CategoryId
);

public record UpdateBookDto(
    string Title,
    decimal Price,
    Guid CategoryId
);

public record BookDto(
    Guid Id,
    string Title,
    string ISBN,
    decimal Price,
    int Stock,
    string Status,
    string AuthorName,
    string CategoryName,
    DateTime CreatedAt
);

public record CreateAuthorDto(string FullName, string? Bio);
public record AuthorDto(Guid Id, string FullName, string? Bio, int BookCount);

public record CreateCategoryDto(string Name);
public record CategoryDto(Guid Id, string Name, int BookCount);
