using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Title).IsRequired().HasMaxLength(200);
            b.Property(x => x.ISBN).IsRequired().HasMaxLength(20);
            b.HasIndex(x => x.ISBN).IsUnique();
            b.Property(x => x.Price).HasColumnType("decimal(18,2)");
            b.HasOne(x => x.Author).WithMany(a => a.Books).HasForeignKey(x => x.AuthorId);
            b.HasOne(x => x.Category).WithMany(c => c.Books).HasForeignKey(x => x.CategoryId);
        });

        modelBuilder.Entity<Author>(a =>
        {
            a.HasKey(x => x.Id);
            a.Property(x => x.FullName).IsRequired().HasMaxLength(150);
        });

        modelBuilder.Entity<Category>(c =>
        {
            c.HasKey(x => x.Id);
            c.Property(x => x.Name).IsRequired().HasMaxLength(100);
        });
    }
}
