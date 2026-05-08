using BookStore.Domain.Common;

namespace BookStore.Domain.Entities;

public class Author : BaseEntity
{
    public string FullName { get; private set; } = default!;
    public string? Bio { get; private set; }
    public ICollection<Book> Books { get; private set; } = new List<Book>();

    protected Author() { }

    public Author(string fullName, string? bio = null)
    {
        FullName = fullName;
        Bio = bio;
    }

    public void Update(string fullName, string? bio)
    {
        FullName = fullName;
        Bio = bio;
        SetUpdated();
    }
}
