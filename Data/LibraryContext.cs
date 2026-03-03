using book_library.Models;
using Microsoft.EntityFrameworkCore;

namespace book_library.Data;

public class LibraryContext : DbContext
{
    public DbSet<Book> Books { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Genre> Genres { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=BookLibrary.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Author configuration
        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(a => a.LastName).IsRequired().HasMaxLength(100);
            entity.Property(a => a.Country).HasMaxLength(100);
        });

        // Genre configuration
        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasKey(g => g.Id);
            entity.Property(g => g.Name).IsRequired().HasMaxLength(100);
            entity.Property(g => g.Description).HasMaxLength(500);
        });

        // Book configuration
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.Property(b => b.Title).IsRequired().HasMaxLength(100);
            entity.Property(b => b.ISBN).HasMaxLength(20);

            // Book <-> Author (many-to-many)
            entity.HasMany(b => b.Authors).WithMany(a => a.Books);

            // Book <-> Genre (many-to-many)
            entity.HasMany(b => b.Genres).WithMany(g => g.Books);
        });
    }
}
