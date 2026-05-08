using BookStore.Domain.Common;

namespace BookStore.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; private set; } = default!;
    public ICollection<Book> Books { get; private set; } = new List<Book>();

    protected Category() { }

    public Category(string name)
    {
        Name = name;
    }

    public void Update(string name)
    {
        Name = name;
        SetUpdated();
    }
}
