using BookStore.Domain.Common;
using BookStore.Domain.Enums;

namespace BookStore.Domain.Entities;

public class Book : BaseEntity
{
    public string Title { get; private set; } = default!;
    public string ISBN { get; private set; } = default!;
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public BookStatus Status { get; private set; }

    public Guid AuthorId { get; private set; }
    public Author Author { get; private set; } = default!;

    public Guid CategoryId { get; private set; }
    public Category Category { get; private set; } = default!;

    protected Book() { }

    public Book(string title, string isbn, decimal price, int stock, Guid authorId, Guid categoryId)
    {
        Title = title;
        ISBN = isbn;
        Price = price;
        Stock = stock;
        AuthorId = authorId;
        CategoryId = categoryId;
        Status = stock > 0 ? BookStatus.Available : BookStatus.OutOfStock;
    }

    public void UpdateStock(int quantity)
    {
        Stock += quantity;
        Status = Stock > 0 ? BookStatus.Available : BookStatus.OutOfStock;
        SetUpdated();
    }

    public void UpdatePrice(decimal newPrice)
    {
        Price = newPrice;
        SetUpdated();
    }

    public void Update(string title, decimal price, Guid categoryId)
    {
        Title = title;
        Price = price;
        CategoryId = categoryId;
        SetUpdated();
    }
}
