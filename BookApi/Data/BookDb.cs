namespace BookApi.Data;
using Microsoft.EntityFrameworkCore;
using BookApi.Models;
using BookApi.Endpoints.Books;
public class BookDb : DbContext
    {
        public BookDb(DbContextOptions<BookDb> options) : base(options) { }

        public DbSet<Book> Books => Set<Book>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>()
                .HasIndex(b => b.ISBN)
                .IsUnique();
        }
    }
